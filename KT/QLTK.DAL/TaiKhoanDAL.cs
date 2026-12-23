using Microsoft.EntityFrameworkCore;
using QLTK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.DAL
{
    public class TaiKhoanDAL
    {
        private readonly QLTKContext _context;

        public TaiKhoanDAL(QLTKContext context)
        {
            _context = context;
        }

        // Lấy toàn bộ tài khoản
        public List<TaiKhoan> GetAll()
        {
            return _context.TaiKhoans
                .AsNoTracking()
                .ToList();
        }

        // Lấy tài khoản theo số tài khoản
        public TaiKhoan? GetBySTK(string stk)
        {
            return _context.TaiKhoans
                .FirstOrDefault(t => t.STK == stk);
        }
    }
}
