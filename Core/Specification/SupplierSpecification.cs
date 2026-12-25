using System;
using Core.Entities;

namespace Core.Specification;

public class SupplierSpecification:BaseSpecification<Supplier>
{
    public SupplierSpecification(string? searchValue):base(s=>string.IsNullOrWhiteSpace(searchValue) || s.SupplierName.ToLower().Contains(searchValue.ToLower()))
    {
         AddOrderByAscending(s => s.Id);
        AddInclude("Addresses.Address.PostalCode.City");
      
    }
     
}
