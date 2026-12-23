using QLTK.DAL;
using QLTK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL _taiKhoanDAL;
        private readonly GiaoDichDAL _giaoDichDAL;

        public TaiKhoanBLL(
            TaiKhoanDAL taiKhoanDAL,
            GiaoDichDAL giaoDichDAL)
        {
            _taiKhoanDAL = taiKhoanDAL;
            _giaoDichDAL = giaoDichDAL;
        }

        // Lấy danh sách tài khoản
        public List<TaiKhoan> GetAll()
        {
            return _taiKhoanDAL.GetAll();
        }

        // Tính số dư cuối kỳ

        public decimal TinhSoDuCuoiKy(string stk)
        {
            var taiKhoan = _taiKhoanDAL.GetBySTK(stk);

            if (taiKhoan == null)
                return 0;

            var danhSachGD = _giaoDichDAL.GetBySTK(stk);

            return taiKhoan.SoDuDauKy + danhSachGD.Sum(g => g.SoTien);
        }

    }
}
