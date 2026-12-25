namespace Core.Entities;

public class SupplierAddress 
{
    public int SupplierId { get; set; }
    public int AddressId { get; set; }
    public required Supplier? Supplier { get; set; }
    public required Address? Address{ get; set; }
}
