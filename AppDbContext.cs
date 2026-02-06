using System.Data.Entity;
using CrudTarefas.Models;

namespace WebApplication1.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("DefaultConnection")
        {
        }

        public DbSet<Tarefa> Tarefas { get; set; }
    }
}
