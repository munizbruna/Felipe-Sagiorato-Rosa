using Microsoft.EntityFrameworkCore;
using EstoqueMaterialC.Api.Models;

namespace EstoqueMaterialC.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<MovimentacaoEstoque> MovimentacaoEstoques  { get; set; }
    }
}
