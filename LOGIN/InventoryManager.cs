using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using LOGIN.Data;
using LOGIN.UI;

namespace LOGIN
{
    public partial class InventoryManager : Form
    {
        List<Product> products = new List<Product>();
        List<Food> menu = new List<Food>();
        readonly Data.MenuRepository menuRepo = new Data.MenuRepository();
        int nextProductId = 1;
        // keep menu purely in-memory (no external file usage)
        private TextBox subItemEditor;

        public InventoryManager()
        {
            InitializeComponent();
            SetupListViews();
            LoadSampleData();
            LoadMenuDefaults();
            RefreshAll();

            // Visuals: base styling set in Designer; further tweaks possible here
            try
            {
                // Ensure theme applied to this form and its child controls
                try { LOGIN.UI.Theme.ApplyFormAndControls(this); } catch { }
            }
            catch { }
        }

        void SetupListViews()
        {
            lsvProducts.Columns.Clear();
            lsvProducts.Columns.Add("Id", 60);
            lsvProducts.Columns.Add("Tên hàng", 260);
            lsvProducts.Columns.Add("Số lượng", 100);
            lsvProducts.Columns.Add("Giá", 120);

            lsvProducts.View = View.Details;
            lsvProducts.FullRowSelect = true;
            lsvProducts.GridLines = true;
            lsvProducts.MultiSelect = false;
            lsvProducts.Scrollable = true;

            lsvMenu.Columns.Clear();
            lsvMenu.Columns.Add("Tên món", 300);
            lsvMenu.Columns.Add("Giá", 120);

            lsvMenu.View = View.Details;
            lsvMenu.FullRowSelect = true;
            lsvMenu.GridLines = true;
            lsvMenu.MultiSelect = false;
            lsvMenu.Scrollable = true;
        }

        void LoadSampleData()
        {
            // sample products
            products.Add(new Product(nextProductId++, "Cà phê bột", 100, 15000m));
            products.Add(new Product(nextProductId++, "Sữa đặc", 50, 8000m));
        }

        void RefreshAll()
        {
            RefreshProducts();
            RefreshMenu();
        }

        void RefreshProducts()
        {
            lsvProducts.Items.Clear();
            foreach (var p in products)
            {
                var lvi = new ListViewItem(p.Id.ToString());
                lvi.SubItems.Add(p.Name);
                lvi.SubItems.Add(p.Quantity.ToString());
                lvi.SubItems.Add(p.Price.ToString("N0"));
                lvi.Tag = p;
                lsvProducts.Items.Add(lvi);
            }

            try
            {
                for (int i = 0; i < lsvProducts.Columns.Count; i++)
                    lsvProducts.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent);
            }
            catch { }
        }

        void RefreshMenu()
        {
            lsvMenu.Items.Clear();
            foreach (var f in menu)
            {
                var lvi = new ListViewItem(f.Name);
                lvi.SubItems.Add(f.Price.ToString("N0"));
                lvi.Tag = f;
                lsvMenu.Items.Add(lvi);
            }

            try
            {
                for (int i = 0; i < lsvMenu.Columns.Count; i++)
                    lsvMenu.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent);
            }
            catch { }

            // enable in-place editing via double-click
            lsvMenu.DoubleClick -= lsv_DoubleClick;
            lsvMenu.DoubleClick += lsv_DoubleClick;
            lsvProducts.DoubleClick -= lsv_DoubleClick;
            lsvProducts.DoubleClick += lsv_DoubleClick;
        }

        // ========== Menu persistence ==========
        // Use in-memory defaults for menu; no external file usage
        void LoadMenuDefaults()
        {
            // Try to load persisted menu first (MenuRepository saves to AppData). If none, fall back to defaults.
            try
            {
                var persisted = menuRepo.Load();
                if (persisted != null && persisted.Count > 0)
                {
                    menu = persisted;
                    return;
                }
            }
            catch { }

            menu.Clear();
            menu.Add(new Food("Cà phê sữa", 20000));
            menu.Add(new Food("Cà phê đen", 18000));
            menu.Add(new Food("Bạc xỉu", 25000));
            menu.Add(new Food("Trà đào", 30000));
            menu.Add(new Food("Nước suối", 10000));
        }

        // kept for compatibility but no-op to prevent any file IO
        void SaveMenuToFile()
        {
            try
            {
                menuRepo.Save(menu);
            }
            catch
            {
                // ignore save failures
            }
        }

        // ========== Product handlers ==========
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var prod = ShowProductDialog();
            if (prod != null)
            {
                prod.Id = nextProductId++;
                products.Add(prod);
                RefreshProducts();

                if (!menu.Any(x => string.Equals(x.Name, prod.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    menu.Add(new Food(prod.Name, prod.Price));
                    SaveMenuToFile();
                    RefreshMenu();
                }
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (lsvProducts.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn 1 sản phẩm để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var lvi = lsvProducts.SelectedItems[0];
            var prod = (Product)lvi.Tag;
            var oldName = prod.Name;
            var edited = ShowProductDialog(prod);
            if (edited != null)
            {
                prod.Name = edited.Name;
                prod.Quantity = edited.Quantity;
                prod.Price = edited.Price;
                RefreshProducts();

                var menuItem = menu.FirstOrDefault(x => string.Equals(x.Name, oldName, StringComparison.OrdinalIgnoreCase));
                if (menuItem != null)
                {
                    menuItem.Name = prod.Name;
                    menuItem.Price = prod.Price;
                }
                else
                {
                    menu.Add(new Food(prod.Name, prod.Price));
                }

                SaveMenuToFile();
                RefreshMenu();
            }
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {
            if (lsvProducts.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn 1 sản phẩm để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var lvi = lsvProducts.SelectedItems[0];
            var prod = (Product)lvi.Tag;

            if (MessageBox.Show($"Xóa sản phẩm '{prod.Name}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            products.Remove(prod);
            RefreshProducts();

            var removed = menu.RemoveAll(x => string.Equals(x.Name, prod.Name, StringComparison.OrdinalIgnoreCase));
            if (removed > 0)
            {
                SaveMenuToFile();
                RefreshMenu();
            }
        }

        // ========== Menu handlers ==========
        private void btnAddMenu_Click(object sender, EventArgs e)
        {
            var f = ShowMenuDialog();
            if (f != null)
            {
                if (!menu.Any(x => string.Equals(x.Name, f.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    menu.Add(f);
                    SaveMenuToFile();
                    RefreshMenu();
                    MessageBox.Show("Đã thêm món vào menu.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Món đã tồn tại trong menu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnEditMenu_Click(object sender, EventArgs e)
        {
            if (lsvMenu.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn 1 món để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var lvi = lsvMenu.SelectedItems[0];
            var food = (Food)lvi.Tag;
            var oldName = food.Name;
            var edited = ShowMenuDialog(food);
            if (edited != null)
            {
                food.Name = edited.Name;
                food.Price = edited.Price;
                SaveMenuToFile();
                RefreshMenu();

                var prod = products.FirstOrDefault(p => string.Equals(p.Name, oldName, StringComparison.OrdinalIgnoreCase));
                if (prod != null)
                {
                    prod.Name = food.Name;
                    prod.Price = food.Price;
                    RefreshProducts();
                }
            }
        }

        private void btnRemoveMenu_Click(object sender, EventArgs e)
        {
            if (lsvMenu.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn 1 món để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var lvi = lsvMenu.SelectedItems[0];
            var food = (Food)lvi.Tag;
            if (MessageBox.Show($"Xóa món '{food.Name}' khỏi menu?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            menu.Remove(food);
            SaveMenuToFile();
            RefreshMenu();
        }

        // ========== Dialog helpers ==========
        Product ShowProductDialog(Product existing = null)
        {
            using (Form f = new Form())
            {
                f.Text = existing == null ? "Thêm sản phẩm" : "Sửa sản phẩm";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(420, 220);
                f.BackColor = Color.Black;

                var lblName = new Label() { Text = "Tên:", ForeColor = Color.Lime, Left = 10, Top = 20, Width = 100 };
                var txtName = new TextBox() { Left = 120, Top = 18, Width = 280, Text = existing?.Name ?? "" };

                var lblQty = new Label() { Text = "Số lượng:", ForeColor = Color.Lime, Left = 10, Top = 60, Width = 100 };
                var txtQty = new TextBox() { Left = 120, Top = 58, Width = 280, Text = existing?.Quantity.ToString() ?? "0" };

                var lblPrice = new Label() { Text = "Giá:", ForeColor = Color.Lime, Left = 10, Top = 100, Width = 100 };
                var txtPrice = new TextBox() { Left = 120, Top = 98, Width = 280, Text = existing?.Price.ToString() ?? "0" };

                var btnOk = new Button() { Text = "OK", Left = 120, Width = 120, Top = 150, DialogResult = DialogResult.OK, BackColor = Color.Green, ForeColor = Color.White };
                var btnCancel = new Button() { Text = "Hủy", Left = 280, Width = 120, Top = 150, DialogResult = DialogResult.Cancel, BackColor = Color.Gray, ForeColor = Color.White };

                f.Controls.Add(lblName);
                f.Controls.Add(txtName);
                f.Controls.Add(lblQty);
                f.Controls.Add(txtQty);
                f.Controls.Add(lblPrice);
                f.Controls.Add(txtPrice);
                f.Controls.Add(btnOk);
                f.Controls.Add(btnCancel);

                f.AcceptButton = btnOk;
                f.CancelButton = btnCancel;

                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        MessageBox.Show("Tên không được rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }
                    if (!int.TryParse(txtQty.Text, out int qty) || qty < 0)
                    {
                        MessageBox.Show("Số lượng không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }
                    if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                    {
                        MessageBox.Show("Giá không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }

                    return new Product { Name = txtName.Text.Trim(), Quantity = qty, Price = price };
                }
            }

            return null;
        }

        Food ShowMenuDialog(Food existing = null)
        {
            using (Form f = new Form())
            {
                f.Text = existing == null ? "Thêm món menu" : "Sửa món menu";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(420, 160);
                f.BackColor = Color.Black;

                var lblName = new Label() { Text = "Tên món:", ForeColor = Color.Lime, Left = 10, Top = 20, Width = 100 };
                var txtName = new TextBox() { Left = 120, Top = 18, Width = 280, Text = existing?.Name ?? "" };

                var lblPrice = new Label() { Text = "Giá:", ForeColor = Color.Lime, Left = 10, Top = 60, Width = 100 };
                var txtPrice = new TextBox() { Left = 120, Top = 58, Width = 280, Text = existing?.Price.ToString() ?? "0" };

                var btnOk = new Button() { Text = "OK", Left = 120, Width = 120, Top = 100, DialogResult = DialogResult.OK, BackColor = Color.Green, ForeColor = Color.White };
                var btnCancel = new Button() { Text = "Hủy", Left = 280, Width = 120, Top = 100, DialogResult = DialogResult.Cancel, BackColor = Color.Gray, ForeColor = Color.White };

                f.Controls.Add(lblName);
                f.Controls.Add(txtName);
                f.Controls.Add(lblPrice);
                f.Controls.Add(txtPrice);
                f.Controls.Add(btnOk);
                f.Controls.Add(btnCancel);

                f.AcceptButton = btnOk;
                f.CancelButton = btnCancel;

                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        MessageBox.Show("Tên món không được rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }
                    if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                    {
                        MessageBox.Show("Giá không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }

                    return new Food(txtName.Text.Trim(), price);
                }
            }

            return null;
        }

        // ========== Menu file helpers exposed for Manager to reuse if needed ==========
        public static List<Food> ReadMenuFileStatic()
        {
            var path = Path.Combine(Application.StartupPath, "menu.txt");
            var list = new List<Food>();
            if (!File.Exists(path)) return list;
            try
            {
                var lines = File.ReadAllLines(path);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split(new[] { '|' }, 2);
                    if (parts.Length != 2) continue;
                    var name = parts[0].Trim();
                    if (decimal.TryParse(parts[1], out decimal price))
                        list.Add(new Food(name, price));
                }
            }
            catch { }
            return list;
        }

        private void lsvMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvMenu.SelectedItems.Count > 0)
            {
                var idx = lsvMenu.SelectedItems[0].Index;
                try { lsvMenu.EnsureVisible(idx); } catch { }
            }
        }

        private void listView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            var lv = sender as ListView;
            if (lv != null && lv.SelectedItems.Count > 0)
            {
                var idx = lv.SelectedItems[0].Index;
                try { lv.EnsureVisible(idx); } catch { }
            }
        }

        // handle double-click to enable in-place editing of a subitem cell
        private void lsv_DoubleClick(object sender, EventArgs e)
        {
            var lv = sender as ListView;
            if (lv == null || lv.SelectedItems.Count == 0) return;
            var lvi = lv.SelectedItems[0];
            var mousePos = lv.PointToClient(Cursor.Position);

            int subIndex = -1;
            for (int i = 0; i < lvi.SubItems.Count; i++)
            {
                var rect = lvi.SubItems[i].Bounds;
                if (rect.Contains(mousePos))
                {
                    subIndex = i;
                    break;
                }
            }

            if (subIndex < 0) return;

            // prevent editing the ID column in products
            if (lv == lsvProducts && subIndex == 0) return;

            StartSubItemEdit(lv, lvi, subIndex);
        }

        void StartSubItemEdit(ListView lv, ListViewItem lvi, int subIndex)
        {
            EndSubItemEdit();

            var rect = lvi.SubItems[subIndex].Bounds;
            subItemEditor = new TextBox();
            subItemEditor.BorderStyle = BorderStyle.FixedSingle;
            subItemEditor.Text = lvi.SubItems[subIndex].Text;
            subItemEditor.SetBounds(rect.X, rect.Y, rect.Width, rect.Height);
            subItemEditor.Leave += SubItemEditor_Leave;
            subItemEditor.KeyDown += SubItemEditor_KeyDown;
            lv.Controls.Add(subItemEditor);
            subItemEditor.Focus();
            subItemEditor.SelectAll();

            // store indices in Tag for commit
            subItemEditor.Tag = new Tuple<ListView, ListViewItem, int>(lv, lvi, subIndex);
        }

        private void SubItemEditor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CommitSubItemEdit();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                EndSubItemEdit();
                e.Handled = true;
            }
        }

        private void SubItemEditor_Leave(object sender, EventArgs e)
        {
            CommitSubItemEdit();
        }

        void CommitSubItemEdit()
        {
            if (subItemEditor == null) return;
            var tuple = subItemEditor.Tag as Tuple<ListView, ListViewItem, int>;
            if (tuple == null) { EndSubItemEdit(); return; }
            var lv = tuple.Item1;
            var lvi = tuple.Item2;
            var subIndex = tuple.Item3;
            var newText = subItemEditor.Text.Trim();

            // validate and apply change depending on which listview and column
            if (lv == lsvMenu)
            {
                var food = lvi.Tag as Food;
                if (food != null)
                {
                    if (subIndex == 0)
                    {
                        var oldName = food.Name;
                        if (string.IsNullOrWhiteSpace(newText)) { EndSubItemEdit(); return; }
                        food.Name = newText;
                        // update corresponding product name if exists
                        var prod = products.FirstOrDefault(p => string.Equals(p.Name, oldName, StringComparison.OrdinalIgnoreCase));
                        if (prod != null)
                        {
                            prod.Name = food.Name;
                            RefreshProducts();
                        }
                    }
                    else if (subIndex == 1)
                    {
                        if (decimal.TryParse(newText, out decimal price) && price >= 0)
                        {
                            food.Price = price;
                            var prod = products.FirstOrDefault(p => string.Equals(p.Name, food.Name, StringComparison.OrdinalIgnoreCase));
                            if (prod != null)
                            {
                                prod.Price = price;
                                RefreshProducts();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Giá không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                RefreshMenu();
            }
            else if (lv == lsvProducts)
            {
                var prod = lvi.Tag as Product;
                if (prod != null)
                {
                    if (subIndex == 1)
                    {
                        var oldName = prod.Name;
                        if (string.IsNullOrWhiteSpace(newText)) { EndSubItemEdit(); return; }
                        prod.Name = newText;
                        // update menu item if exists
                        var menuItem = menu.FirstOrDefault(m => string.Equals(m.Name, oldName, StringComparison.OrdinalIgnoreCase));
                        if (menuItem != null)
                        {
                            menuItem.Name = prod.Name;
                            RefreshMenu();
                        }
                    }
                    else if (subIndex == 2)
                    {
                        if (int.TryParse(newText, out int qty) && qty >= 0) prod.Quantity = qty;
                        else MessageBox.Show("Số lượng không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (subIndex == 3)
                    {
                        if (decimal.TryParse(newText, out decimal price) && price >= 0) prod.Price = price;
                        else MessageBox.Show("Giá không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                RefreshProducts();
            }

            EndSubItemEdit();
        }

        void EndSubItemEdit()
        {
            if (subItemEditor == null) return;
            try
            {
                subItemEditor.Leave -= SubItemEditor_Leave;
                subItemEditor.KeyDown -= SubItemEditor_KeyDown;
                var parent = subItemEditor.Parent;
                if (parent != null) parent.Controls.Remove(subItemEditor);
                subItemEditor.Dispose();
            }
            catch { }
            subItemEditor = null;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabKho_Click(object sender, EventArgs e)
        {

        }
        // (constructor above already applies theme)
    }
}