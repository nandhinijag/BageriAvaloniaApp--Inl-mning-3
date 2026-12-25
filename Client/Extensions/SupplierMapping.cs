using System;
using System.Linq;
using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class SupplierMapping
{
    public static SupplierListDto MapTo(this Supplier supplier)
    {   
        var addresses = supplier.Addresses.Select(sa=>sa.Address)
                                        .Where(address => address is not null)
                                        .Select(address => $"{address!.AddressLine} {address.PostalCode?.Code} {address.PostalCode?.City?.Name}");
        return new SupplierListDto
                {
                    Id = supplier.Id,
                    SupplierName=supplier.SupplierName,
                    ContactPerson = supplier.ContactPerson,
                    Email = supplier.Email,
                    Phone = supplier.Phone is null?"saknas": supplier.Phone,
                    Address = addresses.Any()? string.Join(" , ", addresses) : "saknas"
        };
    }
}
