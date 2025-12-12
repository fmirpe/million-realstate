

namespace RealEstate.Infrastructure.Entities;

public class PropertyImage
{
    public int IdPropertyImage { get; set; }
    public int IdProperty { get; set; }
    public Property Property { get; set; }
    public string File { get; set; }   // URL, path o base64
    public bool Enabled { get; set; }
}
