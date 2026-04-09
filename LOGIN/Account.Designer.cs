namespace LOGIN
{
    partial class Account
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // dgvAccounts
            // 
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            // 
            // btnCreate
            // 
            this.btnCreate = new System.Windows.Forms.Button();
            // 
            // btnEdit
            // 
            this.btnEdit = new System.Windows.Forms.Button();
            // 
            // btnDelete
            // 
            this.btnDelete = new System.Windows.Forms.Button();
            // 
            // btnRefresh
            // 
            this.btnRefresh = new System.Windows.Forms.Button();
            // 
            // txtSearch
            // 
            this.txtSearch = new System.Windows.Forms.TextBox();
            // 
            // lblSearch
            // 
            this.lblSearch = new System.Windows.Forms.Label();
            // 
            // txtId
            // 
            this.txtId = new System.Windows.Forms.TextBox();
            // 
            // txtUsername
            // 
            this.txtUsername = new System.Windows.Forms.TextBox();
            // 
            // txtPassword
            // 
            this.txtPassword = new System.Windows.Forms.TextBox();
            // 
            // txtFullName
            // 
            this.txtFullName = new System.Windows.Forms.TextBox();
            // 
            // txtRole
            // 
            this.txtRole = new System.Windows.Forms.TextBox();
            // 
            // btnSave
            // 
            this.btnSave = new System.Windows.Forms.Button();
            // 
            // btnCancel
            // 
            this.btnCancel = new System.Windows.Forms.Button();
            // 
            // Account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1181, 664);
            this.Name = "Account";
            this.Text = "Thông tin cá nhân ";
            this.ResumeLayout(false);

        }

        #endregion
    }
}