namespace RealEstate.Api.Models;

public class PropertyImageResponse
{
    public int IdPropertyImage { get; set; }
    public int IdProperty { get; set; }
    public string File { get; set; }
    public bool Enabled { get; set; }
}
