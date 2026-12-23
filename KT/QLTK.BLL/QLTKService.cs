using QLTK.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.BLL
{
    public class QLTKService : IDisposable
    {
        private readonly QLTKContext _context;

        public TaiKhoanBLL TaiKhoanBLL { get; }
        public GiaoDichBLL GiaoDichBLL { get; }

        public QLTKService(string connectionString)
        {
            _context = QLTKContextCreator.Create(connectionString);

            var taiKhoanDAL = new TaiKhoanDAL(_context);
            var giaoDichDAL = new GiaoDichDAL(_context);

            TaiKhoanBLL = new TaiKhoanBLL(
                taiKhoanDAL, giaoDichDAL);

            GiaoDichBLL = new GiaoDichBLL(
                giaoDichDAL, taiKhoanDAL);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
