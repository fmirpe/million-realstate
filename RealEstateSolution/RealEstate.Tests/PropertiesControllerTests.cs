using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Controllers;
using RealEstate.Api.Models;
using RealEstate.Infrastructure.Entities;
using RealEstate.Infrastructure.Persistence;

namespace RealEstate.Tests;

public class PropertiesControllerTests
{
    private RealEstateDbContext _context;
    private PropertiesController _controller;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<RealEstateDbContext>()
                .UseInMemoryDatabase(databaseName: "RealEstateTests")
                .Options;
        _context = new RealEstateDbContext(options);

        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();

        var owner = new Owner { IdOwner = 1, Name = "Owner 1" };
        var property = new Property
        {
            IdProperty = 1,
            Name = "House",
            Address = "Street 123",
            Price = 100000,
            CodeInternal = "CODE1",
            Year = 2020,
            IdOwner = 1
        };

        _context.Owners.Add(owner);
        _context.Properties.Add(property);
        _context.SaveChanges();

        _controller = new PropertiesController(_context);
    }

    [Test]
    public async Task ChangePrice_Updates_Price()
    {
        var request = new ChangePriceRequest { Price = 150000 };

        var result = await _controller.ChangePrice(1, request);

        var updated = await _context.Properties.FindAsync(1);
        Assert.AreEqual(150000, updated.Price);
    }

    [Test]
    public async Task ChangePrice_Returns_NotFound_For_Invalid_Id()
    {
        var request = new ChangePriceRequest { Price = 200000 };

        var result = await _controller.ChangePrice(999, request);

        Assert.IsInstanceOf<Microsoft.AspNetCore.Mvc.NotFoundObjectResult>(result);
    }

    [Test]
    public async Task GetProperties_Filters_By_Price_Range()
    {
        _context.Properties.Add(new Property
        {
            IdProperty = 2,
            Name = "Cheap House",
            Address = "Street 1",
            Price = 50000,
            CodeInternal = "C1",
            Year = 2019,
            IdOwner = 1
        });

        _context.Properties.Add(new Property
        {
            IdProperty = 3,
            Name = "Expensive House",
            Address = "Street 2",
            Price = 300000,
            CodeInternal = "C2",
            Year = 2021,
            IdOwner = 1
        });

        _context.SaveChanges();

        var filter = new PropertyFilterRequest
        {
            MinPrice = 60000,
            MaxPrice = 250000
        };

        var actionResult = await _controller.GetProperties(filter);
        var ok = actionResult as Microsoft.AspNetCore.Mvc.OkObjectResult;
        var list = ok.Value as System.Collections.Generic.List<PropertyListItemResponse>;

        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(1, list[0].IdProperty);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }
}