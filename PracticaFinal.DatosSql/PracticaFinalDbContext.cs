using Microsoft.EntityFrameworkCore;
using PracticaFinal.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaFinal.DatosSql
{
    public class PracticaFinalDbContext : DbContext
    {
        public PracticaFinalDbContext(DbContextOptions options) : base(options)
        {

        }
        protected PracticaFinalDbContext()
        {

        }

        public DbSet<Pais> Paises { get; set; }
    }
}
