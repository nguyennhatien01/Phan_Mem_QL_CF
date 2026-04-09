using System;
using System.Data;
using System.Windows.Forms;

namespace LOGIN
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            try { LOGIN.UI.Theme.ApplyFormAndControls(this); } catch { }
        }

        private void btnLoadByDay_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime d = dtpDay.Value.Date;
                var dt = DataProvider.ExecuteQuery("SELECT [Date], BillsCount, Revenue FROM dbo.vw_RevenueByDay WHERE [Date] = @d", new object[] { d });
                dgvResults.DataSource = dt;
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu cho ngày đã chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    FormatResultsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadByMonth_Click(object sender, EventArgs e)
        {
            try
            {
                int y = (int)numYear.Value;
                int m = (int)numMonth.Value;
                var dt = DataProvider.ExecuteQuery("SELECT [Year], [Month], BillsCount, Revenue FROM dbo.vw_RevenueByMonth WHERE [Year] = @y AND [Month] = @m", new object[] { y, m });
                dgvResults.DataSource = dt;
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu cho tháng/năm đã chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    FormatResultsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dtpDay.Value = DateTime.Today;
            numYear.Value = DateTime.Today.Year;
            numMonth.Value = DateTime.Today.Month;

            // grid visual defaults
            try
            {
                dgvResults.BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 30);
                dgvResults.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
                dgvResults.DefaultCellStyle.ForeColor = System.Drawing.Color.Linen;
                dgvResults.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
                dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Linen;
                dgvResults.EnableHeadersVisualStyles = false;
                dgvResults.GridColor = System.Drawing.Color.DimGray;
                dgvResults.BorderStyle = BorderStyle.None;
            }
            catch { }
        }

        void FormatResultsGrid()
        {
            try
            {
                // format common column names
                foreach (DataGridViewColumn col in dgvResults.Columns)
                {
                    if (string.Equals(col.Name, "Revenue", StringComparison.OrdinalIgnoreCase) || string.Equals(col.HeaderText, "Revenue", StringComparison.OrdinalIgnoreCase))
                    {
                        col.DefaultCellStyle.Format = "N0";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
            catch { }
        }
    }
}
