namespace RealEstate.Api.Models;

public class PropertyFilterRequest
{
    public string Name { get; set; }
    public int? Year { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? IdOwner { get; set; }
}
