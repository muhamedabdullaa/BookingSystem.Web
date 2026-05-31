using Microsoft.EntityFrameworkCore;
using DomainLayer.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Models;

namespace Persistence
{
	internal static class SpecificationEvaluator
	{
		public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery,ISpecifications<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>
		{
			var Query = inputQuery;
			
			if(spec.Criteria is not null)
			{
				Query = Query.Where(spec.Criteria);
			}
			if(spec.OrderByAsc is not null)
			{
				Query = Query.OrderBy(spec.OrderByAsc);
			}
		    if (spec.OrderByDesc is not null)
			{
				Query = Query.OrderByDescending(spec.OrderByDesc);
			}
			if (spec.IsPaginated)
			{
				Query = Query.Skip(spec.Skip).Take(spec.Take);
			}
			if (spec.IncludeExpressions is not null && spec.IncludeExpressions.Count > 0)
			{
				//foreach(var expression in spec.IncludeExpressions)
				//{
				//	Query.Include(expression);
				//}
				Query = spec.IncludeExpressions.Aggregate(Query, (current, include) => current.Include(include));
			}

			return Query;
		}
	}
}
