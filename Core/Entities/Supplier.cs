namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string SupplierName { get; set; }
    public required string ContactPerson { get; set; }
    public required string Email { get; set;}
    public string? Phone { get; set; }
    public List<RawMaterial> RawMaterials { get; set; } = [];
    public List<SupplierAddress> Addresses { get; set; } = [];
}
