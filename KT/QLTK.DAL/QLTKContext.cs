using Microsoft.EntityFrameworkCore;
using QLTK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace QLTK.DAL
{
    public class QLTKContext : DbContext
    {
        public QLTKContext(DbContextOptions<QLTKContext> options)
            : base(options)
        {
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }

        public DbSet<GiaoDich> GiaoDiches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Khóa chính TaiKhoan
            modelBuilder.Entity<TaiKhoan>()
                .HasKey(t => t.STK);

            // Quan hệ 1 - nhiều
            modelBuilder.Entity<TaiKhoan>()
                .HasMany(t => t.GiaoDiches)
                .WithOne(g => g.TaiKhoan)
                .HasForeignKey(g => g.STK)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
