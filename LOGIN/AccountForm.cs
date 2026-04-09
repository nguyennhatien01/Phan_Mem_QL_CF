using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LOGIN
{
    public partial class AccountForm : Form
    {
        public AccountForm()
        {
            InitializeComponent();
            this.Load += AccountForm_Load;
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            ConfigureGridColumns();
            LoadAccounts();
        }

        void ConfigureGridColumns()
        {
            dgvAccounts.Columns.Clear();
            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", Visible = false });
            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Username", HeaderText = "Tên đăng nhập" });
            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", HeaderText = "Họ và tên" });
            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "Quyền" });
            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedAt", HeaderText = "Tạo lúc" });
        }

        void LoadAccounts()
        {
            try
            {
                var q = "SELECT Id, Username, FullName, Role, CreatedAt FROM Account ORDER BY Id DESC";
                var dt = DataProvider.ExecuteQuery(q) ?? new DataTable();
                dgvAccounts.Rows.Clear();

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    var key = txtSearch.Text.Trim().ToLower();
                    var view = dt.AsEnumerable()
                        .Where(r => (r["Username"]?.ToString() ?? "").ToLower().Contains(key)
                                 || (r["FullName"]?.ToString() ?? "").ToLower().Contains(key)
                                 || (r["Role"]?.ToString() ?? "").ToLower().Contains(key));
                    foreach (var r in view)
                    {
                        dgvAccounts.Rows.Add(r["Id"], r["Username"], r["FullName"], r["Role"], r["CreatedAt"]);
                    }
                }
                else
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        dgvAccounts.Rows.Add(r["Id"], r["Username"], r["FullName"], r["Role"], r["CreatedAt"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var username = txtUsername.Text.Trim();
                var pass = txtPassword.Text ?? string.Empty;
                var fullname = txtFullName.Text.Trim();
                var role = txtRole.Text.Trim();

                if (string.IsNullOrWhiteSpace(username)) { MessageBox.Show("Tên đăng nhập không được rỗng."); return; }

                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    // insert - require password
                    if (string.IsNullOrWhiteSpace(pass)) { MessageBox.Show("Mật khẩu không được để trống."); return; }
                    var hashed = Security.HashPassword(pass);
                    var sql = $"INSERT INTO Account (Username, Password, FullName, Role, CreatedAt) VALUES (N'{Escape(username)}', N'{Escape(hashed)}', N'{Escape(fullname)}', N'{Escape(role)}', GETDATE())";
                    DataProvider.ExecuteNonQuery(sql);
                }
                else
                {
                    var id = Convert.ToInt32(txtId.Text);
                    if (!string.IsNullOrEmpty(pass))
                    {
                        var hashed = Security.HashPassword(pass);
                        DataProvider.ExecuteNonQuery($"UPDATE Account SET Username = N'{Escape(username)}', Password = N'{Escape(hashed)}', FullName = N'{Escape(fullname)}', Role = N'{Escape(role)}' WHERE Id = {id}");
                    }
                    else
                        DataProvider.ExecuteNonQuery($"UPDATE Account SET Username = N'{Escape(username)}', FullName = N'{Escape(fullname)}', Role = N'{Escape(role)}' WHERE Id = {id}");
                }

                LoadAccounts();
                MessageBox.Show("Lưu thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tài khoản: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id = 0;
                if (dgvAccounts.SelectedRows.Count > 0)
                    id = Convert.ToInt32(dgvAccounts.SelectedRows[0].Cells["Id"].Value);
                else if (!string.IsNullOrWhiteSpace(txtId.Text))
                    id = Convert.ToInt32(txtId.Text);
                else
                {
                    MessageBox.Show("Chọn tài khoản để xóa.");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                DataProvider.ExecuteNonQuery($"DELETE FROM Account WHERE Id = {id}");
                LoadAccounts();
                MessageBox.Show("Đã xóa.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void dgvAccounts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvAccounts.Rows[e.RowIndex];
            txtId.Text = Convert.ToString(row.Cells["Id"].Value);
            txtUsername.Text = Convert.ToString(row.Cells["Username"].Value);
            txtFullName.Text = Convert.ToString(row.Cells["FullName"].Value);
            txtRole.Text = Convert.ToString(row.Cells["Role"].Value);
            txtPassword.Text = string.Empty;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        static string Escape(string s)
        {
            if (s == null) return string.Empty;
            return s.Replace("'", "''");
        }
    }
}
