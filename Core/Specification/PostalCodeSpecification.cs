using System;
using Core.Entities;

namespace Core.Specification;

public class PostalCodeSpecification:BaseSpecification<PostalCode>
{
    public PostalCodeSpecification()
    {
        AddInclude("City");
      
    }
     
}
