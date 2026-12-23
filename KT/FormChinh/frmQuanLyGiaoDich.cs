using QLTK.BLL;
using QLTK.DAL.Models;
using ClosedXML.Excel;
using System.IO;

namespace FormChinh
{
    public partial class frmQuanLyGiaoDich : Form
    {
        public frmQuanLyGiaoDich(QLTKService service)
        {
            InitializeComponent();

            _service = service;
            _taiKhoanBLL = service.TaiKhoanBLL;
            _giaoDichBLL = service.GiaoDichBLL;
            _service = service;
        }

        private readonly QLTKService _service;
        private readonly TaiKhoanBLL _taiKhoanBLL;
        private readonly GiaoDichBLL _giaoDichBLL;

        private void LoadTaiKhoan()
        {
            var danhSach = _taiKhoanBLL.GetAll();

            cboSTK.DataSource = danhSach;
            cboSTK.DisplayMember = "STK";
            cboSTK.ValueMember = "STK";

            if (danhSach.Count > 0)
            {
                cboSTK.SelectedIndex = 0;
            }
        }

        private void LoadGiaoDich()
        {
            if (cboSTK.SelectedValue == null)
                return;

            string stk = cboSTK.SelectedValue.ToString()!;

            var danhSach = _giaoDichBLL.GetBySTK(stk);

            dgvGiaoDich.Rows.Clear();

            foreach (var gd in danhSach)
            {
                string loaiGD = gd.SoTien >= 0 ? "Nhận tiền" : "Rút tiền";

                dgvGiaoDich.Rows.Add(
                    gd.Id,
                    loaiGD,
                    Math.Abs(gd.SoTien),
                    gd.NoiDung
                );
            }
        }

        private void LoadLoaiGiaoDich()
        {
            cboGD.Items.Clear();

            cboGD.Items.Add("Nhận tiền");
            cboGD.Items.Add("Rút tiền");

            cboGD.SelectedIndex = 0;
        }

        private void frmQuanLyGiaoDich_Load(object sender, EventArgs e)
        {
            LoadLoaiGiaoDich();
            LoadTaiKhoan();
            LoadGiaoDich();
        }

        private void cboSTK_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSTK.SelectedValue == null)
                return;

            LoadGiaoDich();
        }

        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvGiaoDich.Rows[e.RowIndex];

            // Lấy ID giao dịch
            int id = Convert.ToInt32(row.Cells["colID"].Value);

            // Tìm giao dịch trong BLL
            var gd = _giaoDichBLL.GetById(id);

            if (gd == null)
                return;

            // Hiển thị loại giao dịch
            cboGD.SelectedItem =
                gd.SoTien >= 0 ? "Nhận tiền" : "Rút tiền";

            // Hiển thị số tiền dạng dương
            txtSoTien.Text = Math.Abs(gd.SoTien).ToString();

            // Hiển thị nội dung
            txtNoiDung.Text = gd.NoiDung ?? "";
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (cboSTK.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản.");
                return;
            }

            // Kiểm tra loại giao dịch
            if (cboGD.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại giao dịch.");
                return;
            }

            // Kiểm tra số tiền
            if (!int.TryParse(txtSoTien.Text.Trim(), out int soTien))
            {
                MessageBox.Show("Số tiền phải là số nguyên.");
                txtSoTien.Focus();
                return;
            }

            string stk = cboSTK.SelectedValue.ToString()!;
            string loaiGD = cboGD.SelectedItem.ToString()!;
            string noiDung = txtNoiDung.Text.Trim();

            bool laRutTien = loaiGD == "Rút tiền";

            // Gọi BLL
            string ketQua = _giaoDichBLL.ThemGiaoDich(
                stk, soTien, noiDung, laRutTien);

            if (ketQua != "SUCCESS")
            {
                MessageBox.Show(ketQua, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Thêm giao dịch thành công!");

            // Làm mới danh sách
            LoadGiaoDich();

            // Xóa nội dung nhập
            txtSoTien.Clear();
            txtNoiDung.Clear();

            cboGD.SelectedIndex = 0;
        }


        private void LoadGiaoDichGuiTien()
        {
            if (cboSTK.SelectedValue == null)
                return;

            string stk = cboSTK.SelectedValue.ToString()!;

            var danhSach = _giaoDichBLL.GetGiaoDichGuiTien(stk);

            dgvGiaoDich.Rows.Clear();

            foreach (var gd in danhSach)
            {
                dgvGiaoDich.Rows.Add(
                    gd.Id,
                    "Nhận tiền",
                    gd.SoTien,
                    gd.NoiDung
                );
            }
        }

        private void mnuGuiTien_Click(object sender, EventArgs e)
        {
            LoadGiaoDichGuiTien();
        }

        private void mnuSoDu_Click(object sender, EventArgs e)
        {
            if (cboSTK.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản.");
                return;
            }

            string stk = cboSTK.SelectedValue.ToString()!;

            decimal soDu = _taiKhoanBLL.TinhSoDuCuoiKy(stk);

            MessageBox.Show(
                $"Số dư cuối kỳ của tài khoản {stk}: {soDu:N0} VNĐ",
                "Số dư cuối kỳ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void XuatExcel(string stk)
        {
            var danhSach = _giaoDichBLL.GetBaoCao(stk);

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveDialog.FileName = $"BaoCaoGiaoDich_{stk}.xlsx";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GiaoDich");

                    // Tiêu đề
                    worksheet.Cell("A1").Value = "BÁO CÁO GIAO DỊCH";
                    worksheet.Range("A1:E1").Merge();

                    worksheet.Cell("A2").Value = "Số tài khoản:";
                    worksheet.Cell("B2").Value = stk;

                    // Header
                    worksheet.Cell("A4").Value = "ID";
                    worksheet.Cell("B4").Value = "Loại giao dịch";
                    worksheet.Cell("C4").Value = "Số tiền";
                    worksheet.Cell("D4").Value = "Nội dung";
                    worksheet.Cell("E4").Value = "Số tài khoản";

                    int row = 5;

                    foreach (var gd in danhSach)
                    {
                        worksheet.Cell(row, 1).Value = gd.Id;
                        worksheet.Cell(row, 2).Value =
                            gd.SoTien >= 0 ? "Nhận tiền" : "Rút tiền";

                        worksheet.Cell(row, 3).Value = Math.Abs(gd.SoTien);
                        worksheet.Cell(row, 4).Value = gd.NoiDung ?? "";
                        worksheet.Cell(row, 5).Value = gd.STK;

                        row++;
                    }

                    // Định dạng
                    worksheet.Range("A1:E1").Style.Font.Bold = true;
                    worksheet.Range("A1:E1").Style.Font.FontSize = 16;
                    worksheet.Range("A1:E1").Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;

                    worksheet.Range("A4:E4").Style.Font.Bold = true;
                    worksheet.Range("A4:E4").Style.Fill.BackgroundColor =
                        XLColor.LightBlue;

                    worksheet.Column(3).Style.NumberFormat.Format = "#,##0";
                    worksheet.Columns().AdjustToContents();

                    // Lưu file
                    workbook.SaveAs(saveDialog.FileName);
                }

                MessageBox.Show(
                    "Xuất báo cáo Excel thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void mnuBaoCao_Click(object sender, EventArgs e)
        {
            if (cboSTK.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản.");
                return;
            }

            string stk = cboSTK.SelectedValue.ToString()!;

            XuatExcel(stk);
        }
    }
}