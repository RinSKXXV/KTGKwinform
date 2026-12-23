using QLTK.DAL;
using QLTK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.BLL
{
    public class GiaoDichBLL
    {
        private readonly GiaoDichDAL _giaoDichDAL;
        private readonly TaiKhoanDAL _taiKhoanDAL;

        public GiaoDichBLL(
            GiaoDichDAL giaoDichDAL,
            TaiKhoanDAL taiKhoanDAL)
        {
            _giaoDichDAL = giaoDichDAL;
            _taiKhoanDAL = taiKhoanDAL;
        }

        // Lấy tất cả giao dịch
        public List<GiaoDich> GetAll()
        {
            return _giaoDichDAL.GetAll();
        }

        // Lấy giao dịch theo tài khoản
        public List<GiaoDich> GetBySTK(string stk)
        {
            return _giaoDichDAL.GetBySTK(stk);
        }

        // Thêm giao dịch
        public string ThemGiaoDich(
            string stk,
            int soTien,
            string? noiDung,
            bool laRutTien)
        {
            // Kiểm tra số tiền
            if (soTien < 1 || soTien > 100000000)
                return "Vui lòng nhập số tiền từ 1-100000000!";

            // Kiểm tra tài khoản
            var taiKhoan = _taiKhoanDAL.GetBySTK(stk);

            if (taiKhoan == null)
                return "Không tìm thấy tài khoản!";

            // Kiểm tra số dư khi rút
            if (laRutTien)
            {
                var giaoDiches = _giaoDichDAL.GetBySTK(stk);

                decimal soDu = taiKhoan.SoDuDauKy
                    + giaoDiches.Sum(g => g.SoTien);

                if (soTien > soDu)
                    return "Tài khoản không đủ số tiền để rút!";
            }

            // Quy đổi số tiền
            int soTienLuu = laRutTien ? -soTien : soTien;

            // Tạo giao dịch mới
            var giaoDich = new GiaoDich
            {
                STK = stk,
                SoTien = soTienLuu,
                NoiDung = noiDung
            };

            _giaoDichDAL.Add(giaoDich);

            return "SUCCESS";
        }

        public GiaoDich? GetById(int id)
        {
            return _giaoDichDAL.GetById(id);
        }

        public List<GiaoDich> GetGiaoDichGuiTien(string stk)
        {
            return _giaoDichDAL.GetBySTK(stk)
                .Where(g => g.SoTien > 0)
                .ToList();
        }

        public List<GiaoDich> GetBaoCao(string stk)
        {
            return _giaoDichDAL.GetBySTK(stk);
        }

    }
}
