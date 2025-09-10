using Microsoft.EntityFrameworkCore;
using BillEase360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillEase360.Infrastructure.Persistence
{
    public class BillEase360Context : DbContext
    {
        public BillEase360Context(DbContextOptions<BillEase360Context> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
