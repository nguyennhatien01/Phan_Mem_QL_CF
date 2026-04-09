namespace LOGIN
{
    partial class Manager
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem adminMenu;
        private System.Windows.Forms.ToolStripMenuItem reportsMenu;
        private System.Windows.Forms.ToolStripMenuItem logoutMenu;

        private System.Windows.Forms.GroupBox groupTables;
        private System.Windows.Forms.GroupBox groupMenu;
        private System.Windows.Forms.GroupBox groupBill;

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelTables;
        private System.Windows.Forms.FlowLayoutPanel panelFoods;

        private System.Windows.Forms.ListView lsvBill;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnOpenOrder;
        private System.Windows.Forms.Button btnConfirmMenu;

        // Payment method controls
        private System.Windows.Forms.GroupBox phuongthuc;
        private System.Windows.Forms.RadioButton rbCash;
        private System.Windows.Forms.RadioButton rbBank;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Manager));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.adminMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.groupTables = new System.Windows.Forms.GroupBox();
            this.flowLayoutPanelTables = new System.Windows.Forms.FlowLayoutPanel();
            this.groupMenu = new System.Windows.Forms.GroupBox();
            this.panelFoods = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOpenOrder = new System.Windows.Forms.Button();
            this.btnConfirmMenu = new System.Windows.Forms.Button();
            this.groupBill = new System.Windows.Forms.GroupBox();
            this.lsvBill = new System.Windows.Forms.ListView();
            this.btnPay = new System.Windows.Forms.Button();
            this.phuongthuc = new System.Windows.Forms.GroupBox();
            this.rbBank = new System.Windows.Forms.RadioButton();
            this.rbCash = new System.Windows.Forms.RadioButton();
            this.menuStrip1.SuspendLayout();
            this.groupTables.SuspendLayout();
            this.groupMenu.SuspendLayout();
            this.groupBill.SuspendLayout();
            this.phuongthuc.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Black;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adminMenu,
            this.reportsMenu,
            this.logoutMenu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1525, 27);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // adminMenu
            // 
            this.adminMenu.BackColor = System.Drawing.Color.Black;
            this.adminMenu.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.adminMenu.ForeColor = System.Drawing.Color.Linen;
            this.adminMenu.Name = "adminMenu";
            this.adminMenu.Size = new System.Drawing.Size(80, 23);
            this.adminMenu.Text = "ADMIN";
            this.adminMenu.Click += new System.EventHandler(this.adminMenu_Click);
            // 
            // reportsMenu
            // 
            this.reportsMenu.BackColor = System.Drawing.Color.Black;
            this.reportsMenu.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.reportsMenu.ForeColor = System.Drawing.Color.Linen;
            this.reportsMenu.Name = "reportsMenu";
            this.reportsMenu.Size = new System.Drawing.Size(81, 23);
            this.reportsMenu.Text = "Báo cáo";
            this.reportsMenu.Click += new System.EventHandler(this.reportsMenu_Click);
            // 
            // logoutMenu
            // 
            this.logoutMenu.BackColor = System.Drawing.Color.Black;
            this.logoutMenu.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.logoutMenu.ForeColor = System.Drawing.Color.Linen;
            this.logoutMenu.Name = "logoutMenu";
            this.logoutMenu.Size = new System.Drawing.Size(96, 23);
            this.logoutMenu.Text = "Đăng xuất";
            this.logoutMenu.Click += new System.EventHandler(this.logoutMenu_Click);
            // 
            // groupTables
            // 
            this.groupTables.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.groupTables.Controls.Add(this.flowLayoutPanelTables);
            this.groupTables.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.groupTables.ForeColor = System.Drawing.Color.Linen;
            this.groupTables.Location = new System.Drawing.Point(4, 30);
            this.groupTables.Name = "groupTables";
            this.groupTables.Size = new System.Drawing.Size(452, 674);
            this.groupTables.TabIndex = 0;
            this.groupTables.TabStop = false;
            this.groupTables.Text = "KHU VỰC BÀN";
            // 
            // flowLayoutPanelTables
            // 
            this.flowLayoutPanelTables.Location = new System.Drawing.Point(6, 25);
            this.flowLayoutPanelTables.Name = "flowLayoutPanelTables";
            this.flowLayoutPanelTables.Size = new System.Drawing.Size(440, 626);
            this.flowLayoutPanelTables.TabIndex = 0;
            // 
            // groupMenu
            // 
            this.groupMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.groupMenu.Controls.Add(this.panelFoods);
            this.groupMenu.Controls.Add(this.btnOpenOrder);
            this.groupMenu.Controls.Add(this.btnConfirmMenu);
            this.groupMenu.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.groupMenu.ForeColor = System.Drawing.Color.Linen;
            this.groupMenu.Location = new System.Drawing.Point(461, 30);
            this.groupMenu.Name = "groupMenu";
            this.groupMenu.Size = new System.Drawing.Size(515, 674);
            this.groupMenu.TabIndex = 1;
            this.groupMenu.TabStop = false;
            this.groupMenu.Text = "MENU MÓN";
            // 
            // panelFoods
            // 
            this.panelFoods.Location = new System.Drawing.Point(4, 76);
            this.panelFoods.Name = "panelFoods";
            this.panelFoods.Size = new System.Drawing.Size(505, 585);
            this.panelFoods.TabIndex = 0;
            this.panelFoods.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFoods_Paint);
            // 
            // btnOpenOrder
            // 
            this.btnOpenOrder.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnOpenOrder.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOpenOrder.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.btnOpenOrder.ForeColor = System.Drawing.Color.Linen;
            this.btnOpenOrder.Location = new System.Drawing.Point(3, 30);
            this.btnOpenOrder.Name = "btnOpenOrder";
            this.btnOpenOrder.Size = new System.Drawing.Size(509, 40);
            this.btnOpenOrder.TabIndex = 1;
            this.btnOpenOrder.Text = "MỞ ORDER";
            this.btnOpenOrder.UseVisualStyleBackColor = false;
            this.btnOpenOrder.Click += new System.EventHandler(this.btnOpenOrder_Click);
            // 
            // btnConfirmMenu
            // 
            this.btnConfirmMenu.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnConfirmMenu.ForeColor = System.Drawing.Color.Linen;
            this.btnConfirmMenu.Location = new System.Drawing.Point(3, 573);
            this.btnConfirmMenu.Name = "btnConfirmMenu";
            this.btnConfirmMenu.Size = new System.Drawing.Size(259, 78);
            this.btnConfirmMenu.TabIndex = 0;
            this.btnConfirmMenu.Text = "XÁC NHẬN";
            this.btnConfirmMenu.UseVisualStyleBackColor = false;
            this.btnConfirmMenu.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // groupBill
            // 
            this.groupBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.groupBill.Controls.Add(this.lsvBill);
            this.groupBill.Controls.Add(this.btnPay);
            this.groupBill.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.groupBill.ForeColor = System.Drawing.Color.Linen;
            this.groupBill.Location = new System.Drawing.Point(979, 30);
            this.groupBill.Name = "groupBill";
            this.groupBill.Size = new System.Drawing.Size(541, 507);
            this.groupBill.TabIndex = 2;
            this.groupBill.TabStop = false;
            this.groupBill.Text = "HÓA ĐƠN";
            // 
            // lsvBill
            // 
            this.lsvBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lsvBill.Dock = System.Windows.Forms.DockStyle.Top;
            this.lsvBill.ForeColor = System.Drawing.Color.Linen;
            this.lsvBill.FullRowSelect = true;
            this.lsvBill.HideSelection = false;
            this.lsvBill.Location = new System.Drawing.Point(3, 30);
            this.lsvBill.Name = "lsvBill";
            this.lsvBill.Size = new System.Drawing.Size(535, 394);
            this.lsvBill.TabIndex = 0;
            this.lsvBill.UseCompatibleStateImageBehavior = false;
            this.lsvBill.View = System.Windows.Forms.View.Details;
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnPay.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnPay.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.btnPay.ForeColor = System.Drawing.Color.Linen;
            this.btnPay.Location = new System.Drawing.Point(3, 440);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(535, 64);
            this.btnPay.TabIndex = 1;
            this.btnPay.Text = "THANH TOÁN";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // phuongthuc
            // 
            this.phuongthuc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.phuongthuc.Controls.Add(this.rbBank);
            this.phuongthuc.Controls.Add(this.rbCash);
            this.phuongthuc.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.phuongthuc.ForeColor = System.Drawing.Color.Linen;
            this.phuongthuc.Location = new System.Drawing.Point(982, 543);
            this.phuongthuc.Name = "phuongthuc";
            this.phuongthuc.Size = new System.Drawing.Size(538, 161);
            this.phuongthuc.TabIndex = 3;
            this.phuongthuc.TabStop = false;
            this.phuongthuc.Text = "PHƯƠNG THỨC THANH TOÁN";
            // 
            // rbBank
            // 
            this.rbBank.AutoSize = true;
            this.rbBank.ForeColor = System.Drawing.Color.Linen;
            this.rbBank.Location = new System.Drawing.Point(20, 95);
            this.rbBank.Name = "rbBank";
            this.rbBank.Size = new System.Drawing.Size(223, 30);
            this.rbBank.TabIndex = 1;
            this.rbBank.TabStop = true;
            this.rbBank.Text = "Chuyển khoản NH";
            this.rbBank.UseVisualStyleBackColor = true;
            // 
            // rbCash
            // 
            this.rbCash.AutoSize = true;
            this.rbCash.ForeColor = System.Drawing.Color.Linen;
            this.rbCash.Location = new System.Drawing.Point(20, 50);
            this.rbCash.Name = "rbCash";
            this.rbCash.Size = new System.Drawing.Size(124, 30);
            this.rbCash.TabIndex = 0;
            this.rbCash.TabStop = true;
            this.rbCash.Text = "Tiền mặt";
            this.rbCash.UseVisualStyleBackColor = true;
            // 
            // Manager
            // 
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1525, 716);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.phuongthuc);
            this.Controls.Add(this.groupTables);
            this.Controls.Add(this.groupMenu);
            this.Controls.Add(this.groupBill);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Manager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Quán Cafe";
            this.Load += new System.EventHandler(this.Manager_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupTables.ResumeLayout(false);
            this.groupMenu.ResumeLayout(false);
            this.groupBill.ResumeLayout(false);
            this.phuongthuc.ResumeLayout(false);
            this.phuongthuc.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}