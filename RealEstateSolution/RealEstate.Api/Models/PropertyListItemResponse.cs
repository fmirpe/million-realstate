namespace RealEstate.Api.Models;

public class PropertyListItemResponse
{
    public int IdProperty { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public decimal Price { get; set; }
    public int Year { get; set; }
    public int IdOwner { get; set; }
}
