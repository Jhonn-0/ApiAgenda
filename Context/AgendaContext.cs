using ESTUDOS.Entitys;
using Microsoft.EntityFrameworkCore;

namespace ESTUDOS.Context
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options) : base(options)
        {
        }

        public DbSet<ContatoEntity> Contatos { get; set; }
    }
}