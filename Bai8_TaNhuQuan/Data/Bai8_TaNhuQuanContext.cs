using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class Bai8_TaNhuQuanContext(DbContextOptions<Bai8_TaNhuQuanContext> options) : IdentityDbContext(options)
{
    public DbSet<Bai8_TaNhuQuan.Models.Category> Category { get; set; } = default!;
    public DbSet<Bai8_TaNhuQuan.Models.Product> Product { get; set; } = default!;
}
