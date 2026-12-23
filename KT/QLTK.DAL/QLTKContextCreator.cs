using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLTK.DAL
{
    public static class QLTKContextCreator
    {
        public static QLTKContext Create(string connectionString)
        {
            var options = new DbContextOptionsBuilder<QLTKContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new QLTKContext(options);
        }
    }
}
