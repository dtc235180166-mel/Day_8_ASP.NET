using Microsoft.EntityFrameworkCore;
using Day_8.Models;
using Microsoft.EntityFrameworkCore;

namespace Day_8;

public class Day_8Context(DbContextOptions<Day_8Context> options) : DbContext(options)
{
    public DbSet<Product> Product { get; set; } = default!;
    public DbSet<Genre> Genre { get; set; } = default!;
    public DbSet<Movie> Movie { get; set; } = default!;
}
