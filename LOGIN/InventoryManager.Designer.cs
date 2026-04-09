namespace LOGIN
{
    partial class InventoryManager
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabKho;
        private System.Windows.Forms.TabPage tabMenu;
        private System.Windows.Forms.ListView lsvProducts;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnEditProduct;
        private System.Windows.Forms.Button btnRemoveProduct;
        private System.Windows.Forms.ListView lsvMenu;
        private System.Windows.Forms.Button btnAddMenu;
        private System.Windows.Forms.Button btnEditMenu;
        private System.Windows.Forms.Button btnRemoveMenu;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InventoryManager));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabKho = new System.Windows.Forms.TabPage();
            this.listView1 = new System.Windows.Forms.ListView();
            this.lsvProducts = new System.Windows.Forms.ListView();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnEditProduct = new System.Windows.Forms.Button();
            this.btnRemoveProduct = new System.Windows.Forms.Button();
            this.tabMenu = new System.Windows.Forms.TabPage();
            this.listView2 = new System.Windows.Forms.ListView();
            this.lsvMenu = new System.Windows.Forms.ListView();
            this.btnAddMenu = new System.Windows.Forms.Button();
            this.btnEditMenu = new System.Windows.Forms.Button();
            this.btnRemoveMenu = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabKho.SuspendLayout();
            this.tabMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabKho);
            this.tabControl1.Controls.Add(this.tabMenu);
            this.tabControl1.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.tabControl1.Location = new System.Drawing.Point(12, 50);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1288, 636);
            this.tabControl1.TabIndex = 1;
            // 
            // tabKho
            // 
            this.tabKho.BackColor = System.Drawing.Color.Black;
            this.tabKho.Controls.Add(this.listView1);
            this.tabKho.Controls.Add(this.lsvProducts);
            this.tabKho.Controls.Add(this.btnAddProduct);
            this.tabKho.Controls.Add(this.btnEditProduct);
            this.tabKho.Controls.Add(this.btnRemoveProduct);
            this.tabKho.Location = new System.Drawing.Point(4, 31);
            this.tabKho.Name = "tabKho";
            this.tabKho.Size = new System.Drawing.Size(1280, 601);
            this.tabKho.TabIndex = 0;
            this.tabKho.Text = "Kho hàng";
            this.tabKho.Click += new System.EventHandler(this.tabKho_Click);
            // 
            // listView1
            // 
            this.listView1.BackColor = System.Drawing.Color.Black;
            this.listView1.ForeColor = System.Drawing.Color.Linen;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(746, 0);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(528, 578);
            this.listView1.TabIndex = 4;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // lsvProducts
            // 
            this.lsvProducts.BackColor = System.Drawing.Color.Black;
            this.lsvProducts.ForeColor = System.Drawing.Color.Linen;
            this.lsvProducts.FullRowSelect = true;
            this.lsvProducts.GridLines = true;
            this.lsvProducts.HideSelection = false;
            this.lsvProducts.Location = new System.Drawing.Point(6, 3);
            this.lsvProducts.Name = "lsvProducts";
            this.lsvProducts.Size = new System.Drawing.Size(528, 578);
            this.lsvProducts.TabIndex = 0;
            this.lsvProducts.UseCompatibleStateImageBehavior = false;
            this.lsvProducts.View = System.Windows.Forms.View.Details;
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnAddProduct.ForeColor = System.Drawing.Color.Linen;
            this.btnAddProduct.Location = new System.Drawing.Point(540, 20);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(200, 40);
            this.btnAddProduct.TabIndex = 1;
            this.btnAddProduct.Text = "Thêm";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // btnEditProduct
            // 
            this.btnEditProduct.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnEditProduct.ForeColor = System.Drawing.Color.Linen;
            this.btnEditProduct.Location = new System.Drawing.Point(540, 70);
            this.btnEditProduct.Name = "btnEditProduct";
            this.btnEditProduct.Size = new System.Drawing.Size(200, 40);
            this.btnEditProduct.TabIndex = 2;
            this.btnEditProduct.Text = "Sửa";
            this.btnEditProduct.UseVisualStyleBackColor = false;
            this.btnEditProduct.Click += new System.EventHandler(this.btnEditProduct_Click);
            // 
            // btnRemoveProduct
            // 
            this.btnRemoveProduct.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnRemoveProduct.ForeColor = System.Drawing.Color.Linen;
            this.btnRemoveProduct.Location = new System.Drawing.Point(540, 120);
            this.btnRemoveProduct.Name = "btnRemoveProduct";
            this.btnRemoveProduct.Size = new System.Drawing.Size(200, 40);
            this.btnRemoveProduct.TabIndex = 3;
            this.btnRemoveProduct.Text = "Xóa";
            this.btnRemoveProduct.UseVisualStyleBackColor = false;
            this.btnRemoveProduct.Click += new System.EventHandler(this.btnRemoveProduct_Click);
            // 
            // tabMenu
            // 
            this.tabMenu.BackColor = System.Drawing.Color.Black;
            this.tabMenu.Controls.Add(this.listView2);
            this.tabMenu.Controls.Add(this.lsvMenu);
            this.tabMenu.Controls.Add(this.btnAddMenu);
            this.tabMenu.Controls.Add(this.btnEditMenu);
            this.tabMenu.Controls.Add(this.btnRemoveMenu);
            this.tabMenu.Location = new System.Drawing.Point(4, 31);
            this.tabMenu.Name = "tabMenu";
            this.tabMenu.Size = new System.Drawing.Size(1280, 601);
            this.tabMenu.TabIndex = 1;
            this.tabMenu.Text = "Menu";
            // 
            // listView2
            // 
            this.listView2.BackColor = System.Drawing.Color.Black;
            this.listView2.ForeColor = System.Drawing.Color.Linen;
            this.listView2.FullRowSelect = true;
            this.listView2.GridLines = true;
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(746, 6);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(528, 578);
            this.listView2.TabIndex = 4;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            this.listView2.SelectedIndexChanged += new System.EventHandler(this.listView2_SelectedIndexChanged);
            // 
            // lsvMenu
            // 
            this.lsvMenu.BackColor = System.Drawing.Color.Black;
            this.lsvMenu.ForeColor = System.Drawing.Color.Linen;
            this.lsvMenu.FullRowSelect = true;
            this.lsvMenu.GridLines = true;
            this.lsvMenu.HideSelection = false;
            this.lsvMenu.Location = new System.Drawing.Point(6, 6);
            this.lsvMenu.Name = "lsvMenu";
            this.lsvMenu.Size = new System.Drawing.Size(528, 577);
            this.lsvMenu.TabIndex = 0;
            this.lsvMenu.UseCompatibleStateImageBehavior = false;
            this.lsvMenu.View = System.Windows.Forms.View.Details;
            this.lsvMenu.SelectedIndexChanged += new System.EventHandler(this.lsvMenu_SelectedIndexChanged);
            // 
            // btnAddMenu
            // 
            this.btnAddMenu.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnAddMenu.ForeColor = System.Drawing.Color.Linen;
            this.btnAddMenu.Location = new System.Drawing.Point(540, 20);
            this.btnAddMenu.Name = "btnAddMenu";
            this.btnAddMenu.Size = new System.Drawing.Size(200, 40);
            this.btnAddMenu.TabIndex = 1;
            this.btnAddMenu.Text = "Thêm món";
            this.btnAddMenu.UseVisualStyleBackColor = false;
            this.btnAddMenu.Click += new System.EventHandler(this.btnAddMenu_Click);
            // 
            // btnEditMenu
            // 
            this.btnEditMenu.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnEditMenu.ForeColor = System.Drawing.Color.Linen;
            this.btnEditMenu.Location = new System.Drawing.Point(540, 70);
            this.btnEditMenu.Name = "btnEditMenu";
            this.btnEditMenu.Size = new System.Drawing.Size(200, 40);
            this.btnEditMenu.TabIndex = 2;
            this.btnEditMenu.Text = "Sửa món";
            this.btnEditMenu.UseVisualStyleBackColor = false;
            this.btnEditMenu.Click += new System.EventHandler(this.btnEditMenu_Click);
            // 
            // btnRemoveMenu
            // 
            this.btnRemoveMenu.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnRemoveMenu.ForeColor = System.Drawing.Color.Linen;
            this.btnRemoveMenu.Location = new System.Drawing.Point(540, 120);
            this.btnRemoveMenu.Name = "btnRemoveMenu";
            this.btnRemoveMenu.Size = new System.Drawing.Size(200, 40);
            this.btnRemoveMenu.TabIndex = 3;
            this.btnRemoveMenu.Text = "Xóa món";
            this.btnRemoveMenu.UseVisualStyleBackColor = false;
            this.btnRemoveMenu.Click += new System.EventHandler(this.btnRemoveMenu_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(760, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ KHO & MENU";
            // 
            // InventoryManager
            // 
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1323, 698);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.ImeMode = System.Windows.Forms.ImeMode.On;
            this.Name = "InventoryManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý kho & menu";
            this.tabControl1.ResumeLayout(false);
            this.tabKho.ResumeLayout(false);
            this.tabMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ListView listView2;
    }
}