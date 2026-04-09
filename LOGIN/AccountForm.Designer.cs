using System.Windows.Forms;
using System.Drawing;

namespace LOGIN
{
    partial class AccountForm
    {
        private Panel panelLeft;
        private Label lblTitleBig;
        private PictureBox pictureBoxBig;
        private Panel panelRight;
        private GroupBox grpForm;
        private TableLayoutPanel tbl;

        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblRole;
        private TextBox txtRole;
        private TextBox txtId;

        private FlowLayoutPanel pnlButtons;
        private Button btnSave;
        private Button btnDelete;
        private Button btnCancel;

        private DataGridView dgvAccounts;
        private TextBox txtSearch;
        private Label lblSearch;

        /// <summary>
        /// Required method for Designer support
        /// </summary>
        private void InitializeComponent()
        {
            this.panelLeft = new Panel();
            this.lblTitleBig = new Label();
            this.pictureBoxBig = new PictureBox();
            this.panelRight = new Panel();
            this.grpForm = new GroupBox();
            this.tbl = new TableLayoutPanel();

            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.lblFullName = new Label();
            this.txtFullName = new TextBox();
            this.lblRole = new Label();
            this.txtRole = new TextBox();
            this.txtId = new TextBox();

            this.pnlButtons = new FlowLayoutPanel();
            this.btnSave = new Button();
            this.btnDelete = new Button();
            this.btnCancel = new Button();

            this.dgvAccounts = new DataGridView();
            this.txtSearch = new TextBox();
            this.lblSearch = new Label();

            // panelLeft
            this.panelLeft.Dock = DockStyle.Left;
            this.panelLeft.Width = 360;
            this.panelLeft.BackColor = Color.Black;

            // lblTitleBig
            this.lblTitleBig.Text = "Coffee Manager";
            this.lblTitleBig.Font = new Font("Cooper Black", 28F, FontStyle.Italic);
            this.lblTitleBig.ForeColor = Color.White;
            this.lblTitleBig.AutoSize = false;
            this.lblTitleBig.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTitleBig.Dock = DockStyle.Top;
            this.lblTitleBig.Height = 120;

            // pictureBoxBig
            this.pictureBoxBig.Dock = DockStyle.Fill;
            this.pictureBoxBig.SizeMode = PictureBoxSizeMode.Zoom;
            try { this.pictureBoxBig.Image = global::LOGIN.Properties.Resources.coffee; } catch { }

            this.panelLeft.Controls.Add(this.pictureBoxBig);
            this.panelLeft.Controls.Add(this.lblTitleBig);

            // panelRight
            this.panelRight.Dock = DockStyle.Fill;
            this.panelRight.BackColor = Color.FromArgb(40, 40, 40);
            this.panelRight.Padding = new Padding(16);

            // grpForm
            this.grpForm.Text = "Qu?n l? tài kho?n";
            this.grpForm.Dock = DockStyle.Fill;
            this.grpForm.ForeColor = Color.FromArgb(220, 220, 220);
            this.grpForm.Font = new Font("Times New Roman", 14F, FontStyle.Bold);

            // table layout
            this.tbl.Dock = DockStyle.Top;
            this.tbl.Height = 220;
            this.tbl.ColumnCount = 2;
            this.tbl.RowCount = 4;
            this.tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            this.tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            this.tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            this.tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            this.tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            this.tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            // labels and textboxes
            this.lblUsername.Text = "Tên ðãng nh?p:"; this.lblUsername.ForeColor = Color.FromArgb(220,220,220); this.lblUsername.AutoSize = true;
            this.txtUsername.Width = 300;
            this.lblPassword.Text = "M?t kh?u:"; this.lblPassword.ForeColor = Color.FromArgb(220,220,220); this.lblPassword.AutoSize = true;
            this.txtPassword.Width = 300; this.txtPassword.UseSystemPasswordChar = true;
            this.lblFullName.Text = "H? và tên:"; this.lblFullName.ForeColor = Color.FromArgb(220,220,220); this.lblFullName.AutoSize = true;
            this.txtFullName.Width = 300;
            this.lblRole.Text = "Vai tr?:"; this.lblRole.ForeColor = Color.FromArgb(220,220,220); this.lblRole.AutoSize = true;
            this.txtRole.Width = 300;
            this.txtId.Visible = false;

            this.tbl.Controls.Add(this.lblUsername, 0, 0); this.tbl.Controls.Add(this.txtUsername, 1, 0);
            this.tbl.Controls.Add(this.lblPassword, 0, 1); this.tbl.Controls.Add(this.txtPassword, 1, 1);
            this.tbl.Controls.Add(this.lblFullName, 0, 2); this.tbl.Controls.Add(this.txtFullName, 1, 2);
            this.tbl.Controls.Add(this.lblRole, 0, 3); this.tbl.Controls.Add(this.txtRole, 1, 3);

            // buttons panel
            this.pnlButtons.Dock = DockStyle.Bottom; this.pnlButtons.Height = 60; this.pnlButtons.FlowDirection = FlowDirection.RightToLeft; this.pnlButtons.Padding = new Padding(8);
            this.btnSave.Text = "Lýu"; this.btnSave.Width = 120; this.btnSave.Height = 44; this.btnSave.BackColor = Color.OliveDrab; this.btnSave.ForeColor = Color.White; this.btnSave.FlatStyle = FlatStyle.Flat; this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnDelete.Text = "Xóa"; this.btnDelete.Width = 120; this.btnDelete.Height = 44; this.btnDelete.BackColor = Color.DarkRed; this.btnDelete.ForeColor = Color.White; this.btnDelete.FlatStyle = FlatStyle.Flat; this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnCancel.Text = "H?y"; this.btnCancel.Width = 120; this.btnCancel.Height = 44; this.btnCancel.BackColor = Color.Gray; this.btnCancel.ForeColor = Color.White; this.btnCancel.FlatStyle = FlatStyle.Flat; this.btnCancel.FlatAppearance.BorderSize = 0;

            this.pnlButtons.Controls.AddRange(new Control[] { this.btnCancel, this.btnDelete, this.btnSave });

            // search and grid
            var topPanel = new Panel() { Dock = DockStyle.Top, Height = 48 };
            this.lblSearch.Text = "T?m:"; this.lblSearch.ForeColor = Color.FromArgb(220,220,220); this.lblSearch.AutoSize = true; this.lblSearch.Left = 8; this.lblSearch.Top = 14;
            this.txtSearch.Left = 52; this.txtSearch.Top = 10; this.txtSearch.Width = 220;
            topPanel.Controls.Add(this.lblSearch);
            topPanel.Controls.Add(this.txtSearch);

            this.dgvAccounts.Dock = DockStyle.Fill;
            this.dgvAccounts.ReadOnly = false;
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.MultiSelect = false;
            this.dgvAccounts.RowHeadersVisible = false;
            this.dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccounts.BackgroundColor = Color.FromArgb(30,30,30);
            this.dgvAccounts.DefaultCellStyle.BackColor = Color.FromArgb(30,30,30);
            this.dgvAccounts.DefaultCellStyle.ForeColor = Color.Linen;

            // add controls to group
            this.grpForm.Controls.Add(this.dgvAccounts);
            this.grpForm.Controls.Add(topPanel);
            this.grpForm.Controls.Add(this.tbl);
            this.grpForm.Controls.Add(this.pnlButtons);

            this.panelRight.Controls.Add(this.grpForm);

            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);

            // wire events
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.dgvAccounts.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvAccounts_CellDoubleClick);
            this.txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadAccounts(); };
        }
    }
}
