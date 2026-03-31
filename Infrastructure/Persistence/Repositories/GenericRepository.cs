using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Context.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
	public class GenericRepository<TEntity, Tkey> : IGenericRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
	{
		private readonly AppDbContext dbContext;

		public GenericRepository(AppDbContext dbContext)
		{
			this.dbContext = dbContext;
		}
		public   async Task AddAsync(TEntity entity) => await dbContext.Set<TEntity>().AddAsync(entity);
		
			
		

		public  void DeleteAsync(TEntity entity) =>  dbContext.Set<TEntity>().Remove(entity);
		

		public async Task<IEnumerable<TEntity>> GetAllAsync() => await dbContext.Set<TEntity>().ToListAsync();
		

		public async Task<TEntity?> GetByIdAsync(Tkey id) => await dbContext.Set<TEntity>().FindAsync(id);

		public void UpdateAsync(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

		#region WithSpecifications
		public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, Tkey> specifications)
		{
			return await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(),specifications).ToListAsync();
		}

		

		public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, Tkey> specifications)
		{
			return await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications).FirstOrDefaultAsync();
		}
		#endregion
	}
}
