using System;

namespace Core.Entities;

public class RawMaterial: BaseEntity
{
    public required string ItemNumber { get; set; }
    public required string ItemName { get; set; }
    public int QuantityInStock { get; set; }
    public decimal PricePerKg { get; set; }
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

   
}
