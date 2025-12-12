
namespace RealEstate.Infrastructure.Entities;

public class Owner
{
    public int IdOwner { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string Photo { get; set; }   // URL o base64
    public DateTime Birthday { get; set; }

    public ICollection<Property> Properties { get; set; }
}
