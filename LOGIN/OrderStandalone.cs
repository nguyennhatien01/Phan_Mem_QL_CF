using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LOGIN.UI;

namespace LOGIN
{
    public partial class OrderStandalone : Form
    {
        List<Food> menu;
        Dictionary<string, BillItem> currentBill
            = new Dictionary<string, BillItem>();
        // parsed table id from constructor tableName (if present like "Bàn 1")
        int tableId = -1;

        public List<BillItem> ResultBill { get; private set; }

        public OrderStandalone(string tableName, List<Food> foods, List<BillItem> oldBill = null)
        {
            InitializeComponent();

            // Styling previously applied via Theme has been inlined into the Designer
            // so you can edit appearance directly in this form's Designer files.

            lblTable.Text = "Bàn: " + tableName;
            // try to extract numeric table id from provided name (e.g. "Bàn 1")
            try
            {
                var digits = new string((tableName ?? string.Empty).Where(char.IsDigit).ToArray());
                if (!string.IsNullOrEmpty(digits) && int.TryParse(digits, out int id))
                    tableId = id;
            }
            catch { }
            menu = foods ?? new List<Food>();

            SetupListView();
            LoadFoods();

            if (oldBill != null)
            {
                foreach (var item in oldBill)
                    if (item != null && !string.IsNullOrEmpty(item.FoodName))
                        currentBill[item.FoodName] = item;

                ShowBill();
            }
        }

        void SetupListView()
        {
            lsvBill.Columns.Add("Món", 120);
            lsvBill.Columns.Add("SL", 40);
            lsvBill.Columns.Add("Giá", 70);
            lsvBill.Columns.Add("Tổng", 80);
        }

        void LoadFoods()
        {
            foreach (var food in menu)
            {
                var f = food; // capture local copy to avoid any closure surprises
                Button btn = new Button()
                {
                    Width = 150,
                    Height = 60,
                    Text = f.Name + "\n" + f.Price.ToString("N0") + "đ",
                    BackColor = Color.Black,
                    ForeColor = Theme.Accent,
                    FlatStyle = FlatStyle.Flat,
                    Tag = f
                };

                try
                {
                    btn.FlatAppearance.BorderColor = Theme.Accent;
                    btn.FlatAppearance.BorderSize = 2;
                }
                catch { }

                btn.Click += (s, e) => AddFood(f);
                panelFoods.Controls.Add(btn);
            }
        }

        void AddFood(Food food)
        {
            if (currentBill.ContainsKey(food.Name))
                currentBill[food.Name].Quantity++;
            else
                currentBill[food.Name] = new BillItem
                {
                    FoodName = food.Name,
                    Quantity = 1,
                    Price = food.Price
                };

            ShowBill();
        }

        void ShowBill()
        {
            lsvBill.Items.Clear();

            foreach (var item in currentBill.Values)
            {
                ListViewItem lv = new ListViewItem(item.FoodName);
                lv.SubItems.Add(item.Quantity.ToString());
                lv.SubItems.Add(item.Price.ToString("N0"));
                lv.SubItems.Add(item.Total.ToString("N0"));

                lsvBill.Items.Add(lv);
            }
            // use standalone controls suffixed with OS
            try { txtTotalOS.Text = GetTotal().ToString("N0"); } catch { }
        }

        private void btnConfirm_Click(object asender, EventArgs e)
        {
            // Return clones to avoid exposing internal references
            ResultBill = currentBill.Values
                .Select(i => new BillItem { FoodName = i.FoodName, Quantity = i.Quantity, Price = i.Price })
                .ToList();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        decimal GetTotal()
        {
            decimal total = 0;

            foreach (var item in currentBill.Values)
            {
                total += item.Total;
            }

            return total;
        }
        private void btnPay_Click(object sender, EventArgs e)
        {
            decimal total = GetTotal();
            decimal cash;

            if (!decimal.TryParse(txtCashOS.Text, out cash))
            {
                MessageBox.Show("Vui lòng nhập tiền khách đưa!");
                return;
            }

            if (cash < total)
            {
                MessageBox.Show("Khách đưa chưa đủ tiền!");
                return;
            }

            decimal change = cash - total;
            txtChangeOS.Text = change.ToString("N0") + " đ";

            // Try to persist bill to database similar to Manager.btnPay_Click
            if (tableId <= 0)
            {
                MessageBox.Show("Không xác định được bàn, không thể lưu hóa đơn vào cơ sở dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // insert Bill
                DataProvider.ExecuteNonQuery($@"
            INSERT INTO Bill(TableId, DateCheckOut, Status)
            VALUES ({tableId}, GETDATE(), 1)
            ");

                // get newest Bill Id
                var dt = DataProvider.ExecuteQuery("SELECT TOP 1 Id FROM Bill ORDER BY Id DESC");
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không thể lấy Id của hóa đơn vừa tạo.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int billId = Convert.ToInt32(dt.Rows[0]["Id"]);

                // save each item
                foreach (var item in currentBill.Values)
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

                MessageBox.Show($"Thanh toán thành công! Tổng: {total.ToString("N0")} đ\nTiền thối: {change.ToString("N0")} đ", "Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear local bill and return empty result; Manager will interpret this as no remaining items
                ResultBill = new List<BillItem>();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblCashOS_Click(object sender, EventArgs e)
        {

        }

        private void lblChangeOS_Click(object sender, EventArgs e)
        {

        }
    }
}
