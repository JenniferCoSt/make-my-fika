
using MakeMyFika.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MakeMyFika.Web.Data;

public class FikaDbContext : DbContext
{
    public DbSet<Pastry> Pastries => Set<Pastry>();
    public DbSet<PastryIngredient> PastryIngredients => Set<PastryIngredient>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    public FikaDbContext(DbContextOptions<FikaDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pastry>(pastry =>
        {
            pastry.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(20);

            pastry.Property(p => p.Topping)
            .HasConversion<string>()
            .HasMaxLength(20);
        });

        modelBuilder.Entity<PastryIngredient>(pastryIng =>
        {
            pastryIng.HasKey(pi => new { pi.PastryId, pi.IngredientId });

            pastryIng.HasOne(pi => pi.Pastry)
            .WithMany(p => p.Ingredients)
            .HasForeignKey(pi => pi.PastryId);

            pastryIng.HasOne(pi => pi.Ingredient)
            .WithMany(i => i.PastryIngredients)
            .HasForeignKey(pi => pi.IngredientId);
        });

        modelBuilder.Entity<Ingredient>(ingredient =>
       {
           ingredient.Property(i => i.Name)
           .IsRequired()
           .HasMaxLength(20);
       });
    }
}
