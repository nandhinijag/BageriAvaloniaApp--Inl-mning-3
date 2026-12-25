using System;

namespace Client.DTOs;

public class RawMaterialListDto
{
    public int Id { get; set; }
    public required string ItemNumber { get; set; }
    public required string ItemName { get; set; }
    public decimal PricePerKg { get; set; }
    public string? Supplier { get; set; }

}
