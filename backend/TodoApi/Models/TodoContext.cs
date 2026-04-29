using Microsoft.EntityFrameworkCore;
namespace TodoApi.Models // (Sesuaikan 'TodoApi' dengan nama proyekmu)
{
    public class TodoContext : DbContext
    {
        public TodoContext(DbContextOptions<TodoContext> options) : base(options)
        {
        }
        // DbSet ini merepresentasikan tabel 'TodoItems' di database
        public DbSet<TodoItem> TodoItems { get; set; } = null;
    }
}
