using MakeMyFika.Web.Models;
using MakeMyFika.Web.Repositories;

namespace MakeMyFika.Tests;

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture> { }

[Collection("Database")]
public class PastryRepositoryDbTests(DatabaseFixture fixture)
{
    [Fact]
    public async Task GetById_ReturnsThePastryWithItsIngredients()
    {
        using var context = fixture.CreateContext();
        var repository = new PastryRepository(context);

        var expected = new List<string> { "grädde", "kardemumma", "mandelmassa", "vetemjöl" };

        var pastry = await repository.GetByIdAsync(3);

        Assert.NotNull(pastry);
        var ingredients = pastry.Ingredients.Select(pi => pi.Ingredient.Name).Order().ToList();
        Assert.Equal(expected, ingredients);

    }

    [Fact]
    public async Task CreateAsync_SavesPastry()
    {
        using var context = fixture.CreateContext();
        using var tx = await context.Database.BeginTransactionAsync();
        var repository = new PastryRepository(context);

        var pastry = new Pastry
        {
            Name = "Kolasnittar",
            Ingredients = [new PastryIngredient {
                Ingredient = new Ingredient {
                    Name = "sirap"}}]
        };

        await repository.CreateAsync(pastry);

        context.ChangeTracker.Clear();
        var saved = await repository.GetByIdAsync(pastry.Id);

        Assert.NotNull(saved);
        Assert.Equal(pastry.Name, saved.Name);
    }
}
