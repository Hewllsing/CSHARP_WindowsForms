using AGP.Models;
using Microsoft.EntityFrameworkCore;

namespace AGP.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Só configura se ainda não estiver configurado
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=10.30.10.1,62444;Database=AGPLIXXX;user=efa0125;password=efa0125@;TrustServerCertificate=True;");
            }
        }
    }
}




