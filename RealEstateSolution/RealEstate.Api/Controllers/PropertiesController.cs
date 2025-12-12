using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Models;
using RealEstate.Infrastructure.Entities;
using RealEstate.Infrastructure.Persistence;
using System.Linq;
using System.Threading.Tasks;

namespace RealEstate.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PropertiesController : ControllerBase
{
    private readonly RealEstateDbContext _context;
    public PropertiesController(RealEstateDbContext context)
    {
        _context = context;
    }
    /// <summary>
    /// Creates a new property and associates it with an existing owner.
    /// </summary>
    /// <remarks>The owner specified by <c>request.IdOwner</c> must exist; otherwise, the request fails with a
    /// bad request response.</remarks>
    /// <param name="request">The details of the property to create, including the owner identifier and property attributes.</param>
    /// <returns>A <see cref="CreatedAtActionResult"/> containing the newly created property's details if successful; a <see
    /// cref="BadRequestObjectResult"/> if the specified owner does not exist or if the request is invalid.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyRequest request)
    {
        // Validación básica
        var owner = await _context.Owners.FindAsync(request.IdOwner);
        if (owner == null)
        {
            return BadRequest($"Owner {request.IdOwner} not found");
        }

        var property = new Property
        {
            Name = request.Name,
            Address = request.Address,
            Price = request.Price,
            CodeInternal = request.CodeInternal,
            Year = request.Year,
            IdOwner = request.IdOwner
        };

        _context.Properties.Add(property);
        await _context.SaveChangesAsync();

        var response = new PropertyResponse
        {
            IdProperty = property.IdProperty,
            Name = property.Name,
            Address = property.Address,
            Price = property.Price,
            CodeInternal = property.CodeInternal,
            Year = property.Year,
            IdOwner = property.IdOwner
        };

        return CreatedAtAction(nameof(GetById), new { id = property.IdProperty }, response);

    }

    /// <summary>
    /// Retrieves the details of a property with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the property to retrieve.</param>
    /// <returns>An <see cref="IActionResult"/> containing the property details if found; otherwise, a <see
    /// cref="NotFoundResult"/> if no property with the specified identifier exists.</returns>

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var property = await _context.Properties
            .Include(p => p.Owner)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.IdProperty == id);

        if (property == null)
            return NotFound();

        var response = new PropertyResponse
        {
            IdProperty = property.IdProperty,
            Name = property.Name,
            Address = property.Address,
            Price = property.Price,
            CodeInternal = property.CodeInternal,
            Year = property.Year,
            IdOwner = property.IdOwner
        };

        return Ok(response);
    }

    /// <summary>
    /// Adds a new image to the specified property.
    /// </summary>
    /// <remarks>This action creates a new image record associated with the given property. The response
    /// includes the details of the created image and a location header referencing the image's retrieval
    /// endpoint.</remarks>
    /// <param name="id">The unique identifier of the property to which the image will be added. Must correspond to an existing property.</param>
    /// <param name="request">The image data and related information to add to the property. Cannot be null.</param>
    /// <returns>A <see cref="CreatedAtActionResult"/> containing the details of the newly added image if the operation is
    /// successful; or a <see cref="NotFoundResult"/> if the specified property does not exist.</returns>

    [HttpPost("{id}/images")]
    public async Task<IActionResult> AddImage(int id, [FromBody] AddPropertyImageRequest request)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property == null)
            return NotFound($"Property {id} not found");

        var image = new PropertyImage
        {
            IdProperty = id,
            File = request.File,
            Enabled = request.Enabled
        };

        _context.PropertyImages.Add(image);
        await _context.SaveChangesAsync();

        var response = new PropertyImageResponse
        {
            IdPropertyImage = image.IdPropertyImage,
            IdProperty = image.IdProperty,
            File = image.File,
            Enabled = image.Enabled
        };

        return CreatedAtAction(nameof(GetImageById), new { id = image.IdPropertyImage }, response);
    }


    /// <summary>
    /// Retrieves the property image with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the property image to retrieve. Must be a positive integer.</param>
    /// <returns>An <see cref="IActionResult"/> containing the property image data if found; otherwise, a 404 Not Found result if
    /// no image exists with the specified identifier.</returns>

    [HttpGet("images/{id}")]
    public async Task<IActionResult> GetImageById(int id)
    {
        var image = await _context.PropertyImages.FindAsync(id);
        if (image == null)
            return NotFound();

        var response = new PropertyImageResponse
        {
            IdPropertyImage = image.IdPropertyImage,
            IdProperty = image.IdProperty,
            File = image.File,
            Enabled = image.Enabled
        };

        return Ok(response);
    }

    /// <summary>
    /// Updates the price of the property with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the property whose price is to be updated. Must correspond to an existing property.</param>
    /// <param name="request">An object containing the new price to set for the property. Cannot be <see langword="null"/>.</param>
    /// <returns>An <see cref="IActionResult"/> that indicates the result of the operation. Returns <see cref="NoContentResult"/>
    /// if the update is successful; returns <see cref="NotFoundResult"/> if the property does not exist.</returns>

    [HttpPut("{id}/price")]
    public async Task<IActionResult> ChangePrice(int id, [FromBody] ChangePriceRequest request)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property == null)
            return NotFound($"Property {id} not found");

        property.Price = request.Price;

        await _context.SaveChangesAsync();

        return NoContent();
    }


    /// <summary>
    /// Updates the details of an existing property with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the property to update.</param>
    /// <param name="request">An object containing the updated property information. Must not be <see langword="null"/>.</param>
    /// <returns>— An <see cref="IActionResult"/> that indicates the result of the operation. Returns <see
    /// cref="NoContentResult"/> if the update is successful, or <see cref="NotFoundResult"/> if a property with the
    /// specified <paramref name="id"/> does not exist.</returns>

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProperty(int id, [FromBody] UpdatePropertyRequest request)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property == null)
            return NotFound($"Property {id} not found");

        property.Name = request.Name;
        property.Address = request.Address;
        property.Price = request.Price;
        property.CodeInternal = request.CodeInternal;
        property.Year = request.Year;
        property.IdOwner = request.IdOwner;

        await _context.SaveChangesAsync();

        return NoContent();
    }


    /// <summary>
    /// Retrieves a list of properties that match the specified filter criteria.
    /// </summary>
    /// <remarks>This method supports filtering by property name, year, minimum and maximum price, and owner
    /// ID. All filter parameters are optional and can be combined. The filter is applied using a logical AND
    /// operation.</remarks>
    /// <param name="filter">An object containing filter options such as property name, year, price range, and owner ID. Only properties
    /// matching the provided criteria are returned. If no filters are specified, all properties are returned.</param>
    /// <returns>An <see cref="IActionResult"/> containing a collection of <see cref="PropertyListItemResponse"/> objects that
    /// represent the matching properties. The collection is empty if no properties match the filter.</returns>

    [HttpGet]
    public async Task<IActionResult> GetProperties([FromQuery] PropertyFilterRequest filter)
    {
        var query = _context.Properties.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(p => p.Name.Contains(filter.Name));

        if (filter.Year.HasValue)
            query = query.Where(p => p.Year == filter.Year.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        if (filter.IdOwner.HasValue)
            query = query.Where(p => p.IdOwner == filter.IdOwner.Value);

        var items = await query
            .Select(p => new PropertyListItemResponse
            {
                IdProperty = p.IdProperty,
                Name = p.Name,
                Address = p.Address,
                Price = p.Price,
                Year = p.Year,
                IdOwner = p.IdOwner
            })
            .ToListAsync();

        return Ok(items);
    }
}
