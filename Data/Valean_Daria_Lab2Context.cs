using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Valean_Daria_Lab2.Models;

namespace Valean_Daria_Lab2.Data
{
    public class Valean_Daria_Lab2Context : DbContext
    {
        public Valean_Daria_Lab2Context (DbContextOptions<Valean_Daria_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Valean_Daria_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Valean_Daria_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    }
}
