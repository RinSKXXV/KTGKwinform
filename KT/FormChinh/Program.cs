using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QLTK.BLL;
using QLTK.DAL;

namespace FormChinh
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string connectionString =
                config.GetConnectionString("QLTKConnection")
                ?? throw new Exception("Không tìm thấy Connection String.");

            using var service = new QLTKService(connectionString);

            Application.Run(new frmQuanLyGiaoDich(service));
        }
    }
}