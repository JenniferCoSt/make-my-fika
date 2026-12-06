
using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Models;
using MakeMyFika.Web.Repositories;
using MakeMyFika.Web.Services;
using Moq;

namespace MakeMyFika.Tests;

public class PastryServiceTests
{
    [Fact]
    public async Task CreateAsync_CreateWithMessyInput_ReturnCleanedData()
    {
        //Arrange
        var mock = new Mock<IPastryRepository>();
        
        mock.Setup(repo => repo.CreateAsync(It.IsAny<Pastry>()).Result)
         .Returns((Pastry p) => p);
         mock.Setup(repo => repo.GetIngredientsByNameAsync(It.IsAny<List<string>>()).Result).Returns(new List<Ingredient>());

        var pastryRequest = new PastryRequestDto
        {
            Name = "Kolasnittar",
            Ingredients = new List<string>() { "vEtEmJöL", "  smör", "siraP ", "SOCKER", "socker" },
            Rating = 4,
            Topping = Topping.None
        };

        var expected = new List<string>() { "vetemjöl", "smör", "sirap", "socker" };

        //Act
        var service = new PastryService(mock.Object);
        var response = await service.CreateAsync(pastryRequest);

        //Assert
        Assert.Equal(expected, response.Ingredients);
    }
}
