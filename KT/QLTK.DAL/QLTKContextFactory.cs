
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QLTK.DAL
{
    public class QLTKContextFactory
        : IDesignTimeDbContextFactory<QLTKContext>
    {
        public QLTKContext CreateDbContext(string[] args)
        {
            var options =
                new DbContextOptionsBuilder<QLTKContext>();

            options.UseSqlServer(
                "Server=.\\SQLEXPRESS;Database=TestQLTK;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate=True;"
            );

            return new QLTKContext(options.Options);
        }
    }
}
