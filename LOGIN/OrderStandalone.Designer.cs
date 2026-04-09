namespace LOGIN
{
    partial class OrderStandalone
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel panelFoods;
        private System.Windows.Forms.ListView lsvBill;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.Label lblTotalOS;
        private System.Windows.Forms.TextBox txtTotalOS;
        private System.Windows.Forms.Label lblCashOS;
        private System.Windows.Forms.TextBox txtCashOS;
        private System.Windows.Forms.Label lblChangeOS;
        private System.Windows.Forms.TextBox txtChangeOS;
        private System.Windows.Forms.Button btnPayOS;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderStandalone));
            this.panelFoods = new System.Windows.Forms.FlowLayoutPanel();
            this.lsvBill = new System.Windows.Forms.ListView();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.lblTable = new System.Windows.Forms.Label();
            this.lblTotalOS = new System.Windows.Forms.Label();
            this.txtTotalOS = new System.Windows.Forms.TextBox();
            this.lblCashOS = new System.Windows.Forms.Label();
            this.txtCashOS = new System.Windows.Forms.TextBox();
            this.lblChangeOS = new System.Windows.Forms.Label();
            this.txtChangeOS = new System.Windows.Forms.TextBox();
            this.btnPayOS = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelFoods
            // 
            this.panelFoods.AutoScroll = true;
            this.panelFoods.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panelFoods.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.panelFoods.Location = new System.Drawing.Point(10, 50);
            this.panelFoods.Name = "panelFoods";
            this.panelFoods.Size = new System.Drawing.Size(752, 714);
            this.panelFoods.TabIndex = 1;
            // 
            // lsvBill
            // 
            this.lsvBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lsvBill.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lsvBill.ForeColor = System.Drawing.Color.Linen;
            this.lsvBill.FullRowSelect = true;
            this.lsvBill.GridLines = true;
            this.lsvBill.HideSelection = false;
            this.lsvBill.Location = new System.Drawing.Point(768, 50);
            this.lsvBill.Name = "lsvBill";
            this.lsvBill.Size = new System.Drawing.Size(527, 576);
            this.lsvBill.TabIndex = 2;
            this.lsvBill.UseCompatibleStateImageBehavior = false;
            this.lsvBill.View = System.Windows.Forms.View.Details;
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnConfirm.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.Linen;
            this.btnConfirm.Location = new System.Drawing.Point(1154, 698);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(141, 51);
            this.btnConfirm.TabIndex = 3;
            this.btnConfirm.Text = "XÁC NHẬN";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // lblTable
            // 
            this.lblTable.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold);
            this.lblTable.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblTable.Location = new System.Drawing.Point(10, 10);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(400, 30);
            this.lblTable.TabIndex = 0;
            this.lblTable.Text = "ORDER";
            // 
            // lblTotalOS
            // 
            this.lblTotalOS.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTotalOS.ForeColor = System.Drawing.Color.Linen;
            this.lblTotalOS.Location = new System.Drawing.Point(765, 642);
            this.lblTotalOS.Name = "lblTotalOS";
            this.lblTotalOS.Size = new System.Drawing.Size(100, 25);
            this.lblTotalOS.TabIndex = 4;
            this.lblTotalOS.Text = "Tổng tiền:";
            // 
            // txtTotalOS
            // 
            this.txtTotalOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtTotalOS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalOS.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTotalOS.ForeColor = System.Drawing.Color.Linen;
            this.txtTotalOS.Location = new System.Drawing.Point(880, 640);
            this.txtTotalOS.Name = "txtTotalOS";
            this.txtTotalOS.ReadOnly = true;
            this.txtTotalOS.Size = new System.Drawing.Size(150, 27);
            this.txtTotalOS.TabIndex = 5;
            // 
            // lblCashOS
            // 
            this.lblCashOS.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCashOS.ForeColor = System.Drawing.Color.Linen;
            this.lblCashOS.Location = new System.Drawing.Point(765, 682);
            this.lblCashOS.Name = "lblCashOS";
            this.lblCashOS.Size = new System.Drawing.Size(100, 25);
            this.lblCashOS.TabIndex = 6;
            this.lblCashOS.Text = "Khách đưa:";
            this.lblCashOS.Click += new System.EventHandler(this.lblCashOS_Click);
            // 
            // txtCashOS
            // 
            this.txtCashOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtCashOS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCashOS.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtCashOS.ForeColor = System.Drawing.Color.Linen;
            this.txtCashOS.Location = new System.Drawing.Point(880, 682);
            this.txtCashOS.Name = "txtCashOS";
            this.txtCashOS.Size = new System.Drawing.Size(150, 27);
            this.txtCashOS.TabIndex = 7;
            // 
            // lblChangeOS
            // 
            this.lblChangeOS.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblChangeOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(160)))), ((int)(((byte)(90)))));
            this.lblChangeOS.Location = new System.Drawing.Point(765, 722);
            this.lblChangeOS.Name = "lblChangeOS";
            this.lblChangeOS.Size = new System.Drawing.Size(100, 25);
            this.lblChangeOS.TabIndex = 8;
            this.lblChangeOS.Text = "Tiền thối:";
            this.lblChangeOS.Click += new System.EventHandler(this.lblChangeOS_Click);
            // 
            // txtChangeOS
            // 
            this.txtChangeOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(160)))), ((int)(((byte)(90)))));
            this.txtChangeOS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChangeOS.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtChangeOS.ForeColor = System.Drawing.Color.White;
            this.txtChangeOS.Location = new System.Drawing.Point(880, 722);
            this.txtChangeOS.Name = "txtChangeOS";
            this.txtChangeOS.ReadOnly = true;
            this.txtChangeOS.Size = new System.Drawing.Size(150, 30);
            this.txtChangeOS.TabIndex = 9;
            // 
            // btnPayOS
            // 
            this.btnPayOS.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnPayOS.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnPayOS.ForeColor = System.Drawing.Color.Linen;
            this.btnPayOS.Location = new System.Drawing.Point(1046, 640);
            this.btnPayOS.Name = "btnPayOS";
            this.btnPayOS.Size = new System.Drawing.Size(132, 50);
            this.btnPayOS.TabIndex = 10;
            this.btnPayOS.Text = "TÍNH TIỀN";
            this.btnPayOS.UseVisualStyleBackColor = false;
            this.btnPayOS.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::LOGIN.Properties.Resources.checkmark;
            this.pictureBox2.Location = new System.Drawing.Point(1069, 692);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(79, 57);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 12;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LOGIN.Properties.Resources.salary;
            this.pictureBox1.Location = new System.Drawing.Point(1184, 633);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(79, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // OrderStandalone
            // 
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1307, 776);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTable);
            this.Controls.Add(this.panelFoods);
            this.Controls.Add(this.lsvBill);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.lblTotalOS);
            this.Controls.Add(this.txtTotalOS);
            this.Controls.Add(this.lblCashOS);
            this.Controls.Add(this.txtCashOS);
            this.Controls.Add(this.lblChangeOS);
            this.Controls.Add(this.txtChangeOS);
            this.Controls.Add(this.btnPayOS);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "OrderStandalone";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Order";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}
