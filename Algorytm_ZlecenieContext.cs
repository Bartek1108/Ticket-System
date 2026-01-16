using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Algorytm_Zlecenie.Models;

namespace Algorytm_Zlecenie.Data
{
    public class Algorytm_ZlecenieContext : DbContext
    {
        public Algorytm_ZlecenieContext (DbContextOptions<Algorytm_ZlecenieContext> options)
            : base(options)
        {
        }

        public DbSet<Algorytm_Zlecenie.Models.Zlecenie> Zlecenie { get; set; }

        public DbSet<Algorytm_Zlecenie.Models.Historia> Historia { get; set; }

        public DbSet<Algorytm_Zlecenie.Models.Status> Status { get; set; }

        public DbSet<Algorytm_Zlecenie.Models.Technik> Technik { get; set; }

        public DbSet<Algorytm_Zlecenie.Models.Uzytkownik> Uzytkownik { get; set; }

        public DbSet<Algorytm_Zlecenie.Models.Rozwiazanie> Rozwiazanie { get; set; }
    }
}
