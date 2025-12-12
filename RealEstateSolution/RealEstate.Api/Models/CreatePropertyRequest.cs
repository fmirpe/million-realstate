namespace RealEstate.Api.Models;

public class CreatePropertyRequest
{
    public string Name { get; set; }
    public string Address { get; set; }
    public decimal Price { get; set; }
    public string CodeInternal { get; set; }
    public int Year { get; set; }
    public int IdOwner { get; set; }
}
