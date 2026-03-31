using DomainLayer.Contracts;
using DomainLayer.Models;
using Persistence.Context.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly AppDbContext dbContext;
		private readonly Dictionary<string, Object> Repositories = [];
		public UnitOfWork(AppDbContext dbContext)
		{
			this.dbContext = dbContext;
		}

		public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
		{
			var typeName = typeof(TEntity).Name;
			if (Repositories.TryGetValue(typeName, out object? value))
				return (IGenericRepository<TEntity, Tkey>)value;
			else
			{
				var repo = new GenericRepository<TEntity, Tkey>(dbContext);
				Repositories[typeName] = repo;
				return repo;
			}

		}

		public async Task<int> SaveChangesAsync()
		{
			
			return await dbContext.SaveChangesAsync();
		}
	}
}
