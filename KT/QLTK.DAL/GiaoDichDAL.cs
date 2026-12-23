using Microsoft.EntityFrameworkCore;
using QLTK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.DAL
{
    public class GiaoDichDAL
    {
        private readonly QLTKContext _context;

        public GiaoDichDAL(QLTKContext context)
        {
            _context = context;
        }

        // Lấy tất cả giao dịch
        public List<GiaoDich> GetAll()
        {
            return _context.GiaoDiches
                .AsNoTracking()
                .ToList();
        }

        // Lấy giao dịch theo tài khoản
        public List<GiaoDich> GetBySTK(string stk)
        {
            return _context.GiaoDiches
                .AsNoTracking()
                .Where(g => g.STK == stk)
                .ToList();
        }

        // Thêm giao dịch
        public void Add(GiaoDich giaoDich)
        {
            _context.GiaoDiches.Add(giaoDich);
            _context.SaveChanges();
        }

        // Lấy giao dịch theo ID
        public GiaoDich? GetById(int id)
        {
            return _context.GiaoDiches
                .FirstOrDefault(g => g.Id == id);
        }
    }
}
