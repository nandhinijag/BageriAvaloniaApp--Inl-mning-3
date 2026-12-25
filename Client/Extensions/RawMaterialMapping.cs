using System;
using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class RawMaterialMapping
{
    public static RawMaterialListDto MapTo(this RawMaterial rawMaterial)
    {
        return new RawMaterialListDto
                {
                    Id = rawMaterial.Id,
                    ItemNumber=rawMaterial.ItemNumber,
                    ItemName = rawMaterial.ItemName,
                    PricePerKg = rawMaterial.PricePerKg,
                    Supplier = rawMaterial.Supplier is null? "saknas" : rawMaterial.Supplier.SupplierName
                };
    }
}
