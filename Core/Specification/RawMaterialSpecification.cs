using System;
using Core.Entities;
using Core.Specification;

namespace Infrastructure.Specification;

public class RawMaterialSpecification:BaseSpecification<RawMaterial>
{
    public RawMaterialSpecification(string? searchValue,string? sort):base(c=>
        string.IsNullOrWhiteSpace(searchValue) || c.ItemName.ToLower().Contains(searchValue.ToLower())
     )
    {
        switch(sort)
        {
            case "priceAsc":
                AddOrderByAscending(c=>c.PricePerKg);
                break;
            case "priceDes":
                AddOrderByDescending(c=>c.PricePerKg);
                break;
            default:
                AddOrderByAscending(c=>c.Id);
                break;
        }   

        AddInclude(c=>c.Supplier!);    
    }
   
}
