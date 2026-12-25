using System;
using System.Linq.Expressions;

namespace Core.Interfaces;

public interface ISpecification<T>
{
    //Where Query
    Expression <Func<T,bool>>? Predicate{get;}
    Expression<Func<T,object>>? OrderByAscending{get;}
    Expression<Func<T,object>>? OrderByDescending{get;}
    //Join Query
    List<Expression<Func<T,object>>> Includes{get;}
    //Nested Join
    List<string>ThenIncludes{get;}
    
}
