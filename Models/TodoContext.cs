using Microsoft.EntityFrameworkCore;

namespace ApiProducto.Models;

public class TodoContext : DbContext
{
    public TodoContext(DbContextOptions<TodoContext> options)
        : base(options)
    {
    }

    public DbSet<Productos> Productos { get; set; } = null!;
}