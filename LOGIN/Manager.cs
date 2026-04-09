using LOGIN.Data;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Printing;
using LOGIN.UI;


namespace LOGIN
{
    public partial class Manager : Form
    {
        List<Table> tables = new List<Table>();
        List<Food> menu = new List<Food>();
        readonly Data.MenuRepository menuRepo = new Data.MenuRepository();  
        Dictionary<int, List<BillItem>> bills = new Dictionary<int, List<BillItem>>();

        Table currentTable;
        Button selectedTableButton;
        ToolTip btnToolTip;

        readonly string menuFilePath = Path.Combine(Application.StartupPath, "menu.txt");

        FileSystemWatcher menuWatcher;

        public Manager()
        {
            InitializeComponent();
            SetupBillView();

            // NOTE: theme styling moved to Designer files so you can edit visuals directly in the Form Designer.
            // Tooltip and visual tweaks for order/confirm button
            try
            {
                try { LOGIN.UI.Theme.ApplyFormAndControls(this); } catch { }
                btnToolTip = new ToolTip();
                btnToolTip.IsBalloon = false;
                btnOpenOrder.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
                btnOpenOrder.Text = "XÁC NHẬN";
                btnToolTip.SetToolTip(btnOpenOrder, "Xác nhận món đã chọn cho bàn hoặc thêm món nếu đã xác nhận.");
            }
            catch { }
        }

        private void Manager_Load(object sender, EventArgs e)
        {
            LoadTables();
            LoadMenu();

            try
            {
                // watch repository file used by InventoryManager so admin changes are seen here
                menuWatcher = new FileSystemWatcher(menuRepo.StorageFolder, Path.GetFileName(menuRepo.FilePath))
                {
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size
                };
                menuWatcher.Changed += MenuWatcher_Changed;
                menuWatcher.Renamed += MenuWatcher_Changed;
                menuWatcher.EnableRaisingEvents = true;
            }
            catch
            {
                // ignore watcher failures
            }
        }

        private void reportsMenu_Click(object sender, EventArgs e)
        {
            try
            {
                using (var rpt = new ReportsForm())
                {
                    this.Hide();
                    rpt.ShowDialog(this);
                    this.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở form Báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MenuWatcher_Changed(object sender, FileSystemEventArgs e)
        {
            try
            {
                if (this.IsHandleCreated && !this.IsDisposed)
                {
                    this.BeginInvoke((Action)(() =>
                    {
                        System.Threading.Thread.Sleep(120);
                        LoadMenu();
                    }));
                }
            }
            catch { }
        }

        void LoadMenu()
        {
            panelFoods.Controls.Clear();
            menu.Clear();

            // Prefer persisted menu from MenuRepository (admin saves here)
            try
            {
                var persisted = menuRepo.Load();
                if (persisted != null && persisted.Count > 0)
                {
                    menu.AddRange(persisted);
                }
                else
                {
                    // fallback to DB
                    try
                    {
                        string query = "SELECT * FROM Food";
                        DataTable dt = DataProvider.ExecuteQuery(query);

                        foreach (DataRow row in dt.Rows)
                        {
                            menu.Add(new Food(
                                row["Name"].ToString(),
                                Convert.ToDecimal(row["Price"]),
                                row.Table.Columns.Contains("Category") ? row["Category"].ToString() : string.Empty
                            ));
                        }
                    }
                    catch
                    {
                        // ignore DB errors
                    }
                }
            }
            catch
            {
                // ignore menu repo load failures
            }

            // final fallback
            if (menu.Count == 0)
            {
                menu.Add(new Food("Cà phê sữa", 20000));
                menu.Add(new Food("Cà phê đen", 18000));
            }

            foreach (var food in menu)
            {
                var f = food;
                Button btn = new Button()
                {
                    Width = 120,
                    Height = 55,
                    Text = f.Name + "\n" + f.Price.ToString("N0") + "đ",
                    Tag = f,
                    BackColor = Color.Black,
                    ForeColor = Theme.Accent,
                    FlatStyle = FlatStyle.Flat
                };

                btn.Click += Food_Click;
                // make button border match accent tone so the visual tone matches the confirm text
                try
                {
                    btn.FlatAppearance.BorderColor = Theme.Accent;
                    btn.FlatAppearance.BorderSize = 2;
                }
                catch { }

                panelFoods.Controls.Add(btn);
            }
        }

        void SetupBillView()
        {
            lsvBill.View = View.Details;
            lsvBill.FullRowSelect = true;
            lsvBill.GridLines = true;
            lsvBill.BackColor = Color.Black;
            lsvBill.ForeColor = Theme.Accent;

            lsvBill.Columns.Add("Món", 120);
            lsvBill.Columns.Add("SL", 40);
            lsvBill.Columns.Add("Giá", 70);
            lsvBill.Columns.Add("Tổng", 80);
        }

        void LoadTables()
        {
            flowLayoutPanelTables.Controls.Clear();
            tables.Clear();

            for (int i = 1; i <= 20; i++)
            {
                Table t = new Table()
                {
                    Id = i,
                    Name = "Bàn " + i,
                    Status = "Trống",
                    IsConfirmed = false
                };

                tables.Add(t);

                Button btn = new Button()
                {
                    Width = 110,
                    Height = 70,
                    Tag = t,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    Font = new Font("Times New Roman", 11, FontStyle.Bold)
                };
                try
                {
                    btn.FlatAppearance.BorderColor = Theme.Accent;
                    btn.FlatAppearance.BorderSize = 2;
                }
                catch { }

                ApplyTableButtonStyle(btn, t);
                btn.Click += Table_Click;

                flowLayoutPanelTables.Controls.Add(btn);
            }

            RefreshTables();
        }

        void ApplyTableButtonStyle(Button btn, Table t)
        {
            // Visuals: if table has a confirmed order, use theme primary; else use empty/occupied colors
            if (t.Status == "Trống")
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
                try { btn.FlatAppearance.BorderColor = Theme.Accent; btn.FlatAppearance.BorderSize = 2; } catch { }
            }
            else if (t.IsConfirmed)
            {
                // confirmed - match confirm button tone (saddle brown + linen text)
                btn.BackColor = Color.SaddleBrown;
                btn.ForeColor = Theme.Accent;
                try { btn.FlatAppearance.BorderColor = Theme.Accent; btn.FlatAppearance.BorderSize = 2; } catch { }
            }
            else
            {
                btn.BackColor = Color.DimGray;
                btn.ForeColor = Theme.Accent;
                try { btn.FlatAppearance.BorderColor = Theme.Accent; btn.FlatAppearance.BorderSize = 2; } catch { }
            }

            btn.Text = t.Name + "\n" + t.Status;
        }

        void RefreshTables()
        {
            foreach (Control control in flowLayoutPanelTables.Controls)
            {
                Button btn = control as Button;
                if (btn == null) continue;

                Table t = btn.Tag as Table;
                if (t == null) continue;

                if (btn == selectedTableButton)
                {
                    // selected table uses same tone as confirm button
                    // use black/white selection tone
                    btn.BackColor = Color.Black;
                    btn.ForeColor = Color.White;
                    try { btn.FlatAppearance.BorderColor = Theme.Accent; btn.FlatAppearance.BorderSize = 2; } catch { }
                    btn.Text = t.Name + "\n" + t.Status;
                    continue;
                }

                ApplyTableButtonStyle(btn, t);
            }
        }

        void Table_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (selectedTableButton != null && selectedTableButton != btn)
            {
                var prevTable = selectedTableButton.Tag as Table;
                if (prevTable != null)
                    ApplyTableButtonStyle(selectedTableButton, prevTable);
            }

            currentTable = btn.Tag as Table;
            selectedTableButton = btn;

            // Use black/white selection tone
            btn.BackColor = Color.Black;
            btn.ForeColor = Color.White;

            ShowBill();

            // Update order button text based on whether this table already has a confirmed order
            try
            {
                if (currentTable != null && currentTable.IsConfirmed)
                    btnOpenOrder.Text = "ORDER THÊM";
                else
                    btnOpenOrder.Text = "XÁC NHẬN";
            }
            catch { }
        }

        void Food_Click(object sender, EventArgs e)
        {
            if (currentTable == null)
            {
                MessageBox.Show("Hãy chọn bàn trước!");
                return;
            }

            Food food = (sender as Button).Tag as Food;

            if (!bills.ContainsKey(currentTable.Id))
                bills[currentTable.Id] = new List<BillItem>();

            var bill = bills[currentTable.Id];
            var item = bill.Find(x => x.FoodName == food.Name);

            if (item != null)
                item.Quantity++;
            else
                bill.Add(new BillItem { FoodName = food.Name, Quantity = 1, Price = food.Price });

            currentTable.Status = "Có khách";

            RefreshTables();
            ShowBill();
        }

        void ShowBill()
        {
            lsvBill.Items.Clear();

            if (currentTable == null || !bills.ContainsKey(currentTable.Id))
                return;

            decimal total = 0m;

            foreach (var item in bills[currentTable.Id])
            {
                decimal lineTotal = item.Quantity * item.Price;
                total += lineTotal;

                ListViewItem lvi = new ListViewItem(item.FoodName);
                lvi.SubItems.Add(item.Quantity.ToString());
                lvi.SubItems.Add(item.Price.ToString("N0"));
                lvi.SubItems.Add(lineTotal.ToString("N0"));

                lsvBill.Items.Add(lvi);
            }

            ListViewItem totalRow = new ListViewItem("TỔNG");
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add(total.ToString("N0") + " đ");
            totalRow.ForeColor = Color.Yellow;

            lsvBill.Items.Add(totalRow);
        }

        private void btnOpenOrder_Click(object sender, EventArgs e)
        {
            if (currentTable == null)
            {
                MessageBox.Show("Hãy chọn bàn trước!");
                return;
            }

            // If table already has a confirmed order, open Order dialog to add more items
            if (currentTable.IsConfirmed)
            {
                List<BillItem> old = bills.ContainsKey(currentTable.Id) ? bills[currentTable.Id] : null;
                OrderStandalone f = new OrderStandalone(currentTable.Name, menu, old);

                if (f.ShowDialog() == DialogResult.OK)
                {
                    bills[currentTable.Id] = f.ResultBill ?? new List<BillItem>();

                    currentTable.Status =
                        bills[currentTable.Id].Count > 0
                        ? "Có khách"
                        : "Trống";

                    RefreshTables();
                    ShowBill();
                }

                return;
            }

            // If not yet confirmed: if there are items in current in-memory bill, confirm them
            if (bills.ContainsKey(currentTable.Id) && bills[currentTable.Id].Count > 0)
            {
                currentTable.IsConfirmed = true;
                currentTable.Status = "Có khách";
                btnOpenOrder.Text = "ORDER THÊM";
                RefreshTables();
                MessageBox.Show("Đã xác nhận order cho " + currentTable.Name, "Xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Otherwise open Order dialog to create an order (not auto-confirmed)
            {
                List<BillItem> old = bills.ContainsKey(currentTable.Id) ? bills[currentTable.Id] : null;
                OrderStandalone f = new OrderStandalone(currentTable.Name, menu, old);

                if (f.ShowDialog() == DialogResult.OK)
                {
                    bills[currentTable.Id] = f.ResultBill ?? new List<BillItem>();

                    currentTable.Status =
                        bills[currentTable.Id].Count > 0
                        ? "Có khách"
                        : "Trống";

                    RefreshTables();
                    ShowBill();
                }
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (currentTable == null) return;

            if (!bills.ContainsKey(currentTable.Id) || bills[currentTable.Id].Count == 0)
            {
                MessageBox.Show("Không có hóa đơn để thanh toán.");
                return;
            }

            // Tính tổng tiền
            decimal total = 0m;
            foreach (var item in bills[currentTable.Id])
                total += item.Quantity * item.Price;

            // ===== THANH TOÁN TIỀN MẶT =====
            if (rbCash.Checked)
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Tổng tiền: {total.ToString("N0")} đ\nNhập tiền khách đưa:",
                    "Thanh toán tiền mặt",
                    "");

                if (string.IsNullOrEmpty(input)) return;

                if (!decimal.TryParse(input, out decimal cash))
                {
                    MessageBox.Show("Nhập số không hợp lệ!");
                    return;
                }

                if (cash < total)
                {
                    MessageBox.Show("Khách đưa chưa đủ tiền!");
                    return;
                }

                decimal change = cash - total;

                MessageBox.Show(
                    $"Tổng: {total.ToString("N0")} đ\nKhách đưa: {cash.ToString("N0")} đ\nTiền thối: {change.ToString("N0")} đ",
                    "Thanh toán thành công");
            }
            else if (rbBank.Checked)
            {
                MessageBox.Show(
                    $"Thanh toán chuyển khoản thành công!\nTổng: {total.ToString("N0")} đ",
                    "Thông báo");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán!");
                return;
            }
            // tạo bill
            DataProvider.ExecuteNonQuery($@"
            INSERT INTO Bill(TableId, DateCheckOut, Status)
            VALUES ({currentTable.Id}, GETDATE(), 1)
            ");

            // lấy BillId mới nhất
            var dt = DataProvider.ExecuteQuery("SELECT TOP 1 Id FROM Bill ORDER BY Id DESC");
            int billId = Convert.ToInt32(dt.Rows[0]["Id"]);

            // lưu từng món
            foreach (var item in bills[currentTable.Id])
            {
                string query = "SELECT Id FROM Food WHERE Name = @name";
                DataTable food = DataProvider.ExecuteQuery(query, new object[] { item.FoodName });
                if (food.Rows.Count == 0) continue;
                int foodId = Convert.ToInt32(food.Rows[0]["Id"]);

                DataProvider.ExecuteNonQuery($@"
            INSERT INTO BillItem(BillId, FoodId, Quantity, Price)
            VALUES ({billId}, {foodId}, {item.Quantity}, {item.Price})
            ");
            }

            // ===== RESET SAU THANH TOÁN =====
            bills.Remove(currentTable.Id);
            currentTable.Status = "Trống";
            currentTable.IsConfirmed = false;

            selectedTableButton = null;
            currentTable = null;

            RefreshTables();
            ShowBill();
        }

        private void adminMenu_Click(object sender, EventArgs e)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Nhập mật khẩu quản lý";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ClientSize = new Size(360, 140);
                dlg.BackColor = Color.Black;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ShowIcon = false;

                var lbl = new Label() { Text = "Mật khẩu:", ForeColor = Theme.Accent, Left = 12, Top = 18, Width = 320 };
                var txt = new TextBox() { Left = 12, Top = 48, Width = 320 };
                txt.UseSystemPasswordChar = true;
                txt.MaxLength = 100;

                var btnOk = new Button() { Text = "OK", Left = 60, Width = 100, Top = 82, DialogResult = DialogResult.OK, BackColor = Color.SaddleBrown, ForeColor = Theme.Accent };
                var btnCancel = new Button() { Text = "Hủy", Left = 200, Width = 100, Top = 82, DialogResult = DialogResult.Cancel, BackColor = Color.Gray, ForeColor = Theme.Accent };

                dlg.Controls.Add(lbl);
                dlg.Controls.Add(txt);
                dlg.Controls.Add(btnOk);
                dlg.Controls.Add(btnCancel);
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    var entered = txt.Text ?? string.Empty;
                    const string AdminPassword = "2401";
                    if (string.Equals(entered, AdminPassword, StringComparison.Ordinal))
                    {
                        using (var inv = new InventoryManager())
                        {
                            this.Hide();
                            inv.ShowDialog(this);
                            this.Show();
                        }

                        LoadMenu();
                    }
                    else
                    {
                        MessageBox.Show("Mật khẩu quản lý không chính xác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }   

        private void logoutMenu_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            try
            {
                this.Hide();
                using (var login = new Login())
                {
                    login.ShowDialog();
                }
            }
            finally
            {
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        // Updated implementation for group menu confirm button (button1 -> "XÁC NHẬN")
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (currentTable == null)
            {
                MessageBox.Show("Hãy chọn bàn trước!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If already confirmed: open Order dialog to add more items
            if (currentTable.IsConfirmed)
            {
                List<BillItem> old = bills.ContainsKey(currentTable.Id) ? bills[currentTable.Id] : null;
                OrderStandalone f = new OrderStandalone(currentTable.Name, menu, old);

                if (f.ShowDialog() == DialogResult.OK)
                {
                    bills[currentTable.Id] = f.ResultBill ?? new List<BillItem>();

                    currentTable.Status =
                        bills[currentTable.Id].Count > 0
                        ? "Có khách"
                        : "Trống";

                    RefreshTables();
                    ShowBill();
                }

                return;
            }

            // If there are items in memory for this table, confirm them
            if (bills.ContainsKey(currentTable.Id) && bills[currentTable.Id].Count > 0)
            {
                currentTable.IsConfirmed = true;
                currentTable.Status = "Có khách";
                try { btnOpenOrder.Text = "ORDER THÊM"; } catch { }

                RefreshTables();
                ShowBill();

                MessageBox.Show("Đã xác nhận order cho " + currentTable.Name, "Xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Otherwise open Order dialog to create an order and auto-confirm on OK
            {
                List<BillItem> old = bills.ContainsKey(currentTable.Id) ? bills[currentTable.Id] : null;
                OrderStandalone f = new OrderStandalone(currentTable.Name, menu, old);

                if (f.ShowDialog() == DialogResult.OK)
                {
                    bills[currentTable.Id] = f.ResultBill ?? new List<BillItem>();

                    if (bills[currentTable.Id].Count > 0)
                    {
                        currentTable.IsConfirmed = true;
                        currentTable.Status = "Có khách";
                        try { btnOpenOrder.Text = "ORDER THÊM"; } catch { }
                    }
                    else
                    {
                        currentTable.IsConfirmed = false;
                        currentTable.Status = "Trống";
                    }

                    RefreshTables();
                    ShowBill();

                    if (currentTable.IsConfirmed)
                        MessageBox.Show("Đã xác nhận order cho " + currentTable.Name, "Xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Fixed confirm button implementation:
        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (currentTable == null)
            {
                MessageBox.Show("Hãy chọn bàn trước!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!bills.ContainsKey(currentTable.Id) || bills[currentTable.Id].Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món trước khi xác nhận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentTable.IsConfirmed = true;
            currentTable.Status = "Có khách";
            try
            {
                btnOpenOrder.Text = "ORDER THÊM";
            }
            catch { }

            RefreshTables();
            ShowBill();

            MessageBox.Show($"Đã xác nhận order cho {currentTable.Name}!", "Xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Helper: find table button by table name (used if needed elsewhere)
        private Button GetTableButton(string tableName)
        {
            foreach (Control ctrl in flowLayoutPanelTables.Controls)
            {
                var btn = ctrl as Button;
                var t = btn?.Tag as Table;
                if (t != null && string.Equals(t.Name, tableName, StringComparison.OrdinalIgnoreCase))
                    return btn;
            }
            return null;
        }

        private void panelFoods_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    public class Table
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = "Trống";
        // indicates that the current order for this table has been confirmed
        public bool IsConfirmed { get; set; } = false;
    }
}
