using System;
using System.Data;
using System.Windows.Forms;

namespace LOGIN
{
    public partial class Login : Form
    {
        // When true, skip the "are you sure" confirmation on FormClosing (used when logging in)
        private bool suppressCloseConfirmation = false;


        public Login()
        {
            InitializeComponent();
            this.Load += Login_Load;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e) // nút thoát đăng nhập 
        {
            Application.Exit();
        }

            private void button1_Click(object sender, EventArgs e)
            {
                string username = textBox1.Text.Trim();
                string password = textBox2.Text;

                // Lấy tài khoản theo username rồi so sánh mật khẩu lưu trong DB
                try
                {
                    var dt = DataProvider.ExecuteQuery("SELECT * FROM Account WHERE Username = @u", new object[] { username });
                    if (dt == null || dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                        return;
                    }

                    var stored = Convert.ToString(dt.Rows[0]["Password"] ?? string.Empty);
                    var hashedInput = Security.HashPassword(password);

                    // Nếu stored là hash hoặc stored là plaintext, chấp nhận khi trùng
                if (string.Equals(stored, hashedInput, StringComparison.OrdinalIgnoreCase) || stored == password)
                {
                    // suppress confirmation dialog when closing due to successful login
                    suppressCloseConfirmation = true;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi kiểm tra đăng nhập: " + ex.Message);
                }
            }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {
            // if DB connection fails, notify user (ConnectionForm not present in this build)
            if (!DataProvider.TestConnection(out string error))
            {
                MessageBox.Show("Không thể kết nối tới CSDL: " + error + "\nVui lòng cấu hình kết nối trong phần cài đặt.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Ensure default admin account exists (username: nhattien, password: 2401)
            try
            {
                var dt = DataProvider.ExecuteQuery("SELECT COUNT(*) AS C FROM Account");
                if (dt != null && dt.Rows.Count > 0)
                {
                    int c = Convert.ToInt32(dt.Rows[0][0]);
                    if (c == 0)
                    {
                        // store hashed default password to match Security.HashPassword used during login
                        DataProvider.ExecuteNonQuery($"INSERT INTO Account (Username, Password, FullName, Role, CreatedAt) VALUES (N'nhattien', N'{Security.HashPassword("2401")}', N'Nhật Tiến', N'Admin', GETDATE())");
                    }
                }
            }
            catch
            {
                // ignore - table may not exist or DB not initialized
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e) // thông báo thoát 
        {
            if (!suppressCloseConfirmation)
            {
                if (MessageBox.Show("Có thiệc là muốn thoát không?", "⚠️Thông báo⚠️", MessageBoxButtons.OKCancel) != System.Windows.Forms.DialogResult.OK)
                {
                    e.Cancel = true;
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}