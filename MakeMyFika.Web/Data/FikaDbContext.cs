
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

            pastry.HasIndex(p => p.Name).IsUnique();

            pastry.HasData(
                new Pastry { Id = 1, Name = "Kanelbulle", Rating = 3, Topping = Topping.Parlsocker },
                new Pastry { Id = 2, Name = "Kladdkaka", Rating = 5, Topping = Topping.Florsocker },
                new Pastry { Id = 3, Name = "Semla", Rating = 4, Topping = Topping.Gradde },
                new Pastry { Id = 4, Name = "Choklad Cupcake", Rating = 2, Topping = Topping.Glasyr },
                new Pastry { Id = 5, Name = "Lussekatt", Rating = 5, Topping = Topping.None }
            );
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

            pastryIng.HasData(
                new PastryIngredient { PastryId = 1, IngredientId = 1, Amount = "8 dl" },
                new PastryIngredient { PastryId = 1, IngredientId = 2, Amount = "150 g" },
                new PastryIngredient { PastryId = 1, IngredientId = 3, Amount = "2 msk" },
                new PastryIngredient { PastryId = 1, IngredientId = 4, Amount = "1 dl" },
                new PastryIngredient { PastryId = 2, IngredientId = 1, Amount = "1 dl" },
                new PastryIngredient { PastryId = 2, IngredientId = 2, Amount = "100 g" },
                new PastryIngredient { PastryId = 2, IngredientId = 5, Amount = "4 msk" },
                new PastryIngredient { PastryId = 3, IngredientId = 1, Amount = "6 dl" },
                new PastryIngredient { PastryId = 3, IngredientId = 9, Amount = "1 tsk" },
                new PastryIngredient { PastryId = 3, IngredientId = 6, Amount = "200 g" },
                new PastryIngredient { PastryId = 3, IngredientId = 7, Amount = "3 dl" },
                new PastryIngredient { PastryId = 4, IngredientId = 1, Amount = "3 dl" },
                new PastryIngredient { PastryId = 4, IngredientId = 5, Amount = "3 msk" },
                new PastryIngredient { PastryId = 4, IngredientId = 2, Amount = "100 g" },
                new PastryIngredient { PastryId = 5, IngredientId = 1, Amount = "14 dl" },
                new PastryIngredient { PastryId = 5, IngredientId = 2, Amount = "150 g" },
                new PastryIngredient { PastryId = 5, IngredientId = 8, Amount = "1 g" }
            );
        });

        modelBuilder.Entity<Ingredient>(ingredient =>
       {
           ingredient.Property(i => i.Name)
           .IsRequired()
           .HasMaxLength(20);

           ingredient.HasIndex(i => i.Name).IsUnique();

           ingredient.HasData(
            new Ingredient { Id = 1, Name = "vetemjöl" },
            new Ingredient { Id = 2, Name = "smör" },
            new Ingredient { Id = 3, Name = "kanel" },
            new Ingredient { Id = 4, Name = "socker" },
            new Ingredient { Id = 5, Name = "kakao" },
            new Ingredient { Id = 6, Name = "mandelmassa" },
            new Ingredient { Id = 7, Name = "grädde" },
            new Ingredient { Id = 8, Name = "saffran" },
            new Ingredient { Id = 9, Name = "kardemumma" }
           );
       });
    }
}
