using Microsoft.EntityFrameworkCore;

public sealed record Item(int Id, string Name);

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>().HasData(new Item(1, "Notebook"), new Item(2, "Pencil"));
    }
}
