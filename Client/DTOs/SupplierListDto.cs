using System;

namespace Client.DTOs;

public class SupplierListDto
{
    public int Id { get; set; }
    public int RowNumber { get; set; }
    public required string SupplierName { get; set; }
    public required string ContactPerson { get; set; }
    public required string Email { get; set;}    
    public string? Phone { get; set; }
    public required string Address { get; set; }

}
