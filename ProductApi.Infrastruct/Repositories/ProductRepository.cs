using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Enities;
using ProductApi.Infrastructure.Data;
using VTTShop.SharedLibrary.Logs;
using VTTShop.SharedLibrary.Responses;

namespace ProductApi.Infrastructure.Repositories
{
    internal class ProductRepository(ProductDbContext context) : IProduct
    {
        public async Task<Response> CreateAsync(Product entity)
        {
            try
            {
                //Check if product already exists
                var getProduct = await GetByAsync(_ => _.Name.Equals(entity.Name));
                if(getProduct is not null && string.IsNullOrEmpty(getProduct!.Name))
                {
                    return new Response(false, $"{entity.Name} already added");
                }

                var currentEntity = context.products.Add(entity).Entity;
                await context.SaveChangesAsync();
                if (currentEntity is not null && currentEntity.Id > 0)
                {
                    return new Response(true, $"{entity.Name} added to databsae successfully");
                }
                else
                {
                    return new Response(false, $"Error occurred while adding {entity.Name}");
                }
            }
            catch (Exception ex)
            {
                //Log to original exception
                LogExceptions.LogException(ex);

                // Display scary-free message to the client
                return new Response(false, "Error occurred adding new product.");
            }
        }

        public async Task<Response> DeleteAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product is null)
                {
                    return new Response(false, $"{entity.Name} not found.");
                }
                context.products.Remove(product);
                await context.SaveChangesAsync();
                return new Response(true, $"{entity.Name} deleted successfully.");
            }
            catch (Exception ex)
            {
                //Log to original exception
                LogExceptions.LogException(ex);

                // Display scary-free message to the client
                return new Response(false, "Error occurred deleting product.");
            }
        }

        public async Task<Product> FindByIdAsync(int id)
        {
            try
            {
                var product = await context.products.FindAsync(id);
                return product is not null ? product : null!;
            }
            catch (Exception ex)
            {
                //Log to original exception
                LogExceptions.LogException(ex);

                // Display scary-free message to the client
                throw new Exception("Error occurred retrieving product.");
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                var products = await context.products.AsNoTracking().ToListAsync();
                return products is not null ? products : null!;
            }
            catch (Exception ex)
            {
                //Log to original exception
                LogExceptions.LogException(ex);

                // Display scary-free message to the client
                throw new InvalidOperationException("Error occurred retrieving products.");
            }
        }

        public async Task<Product> GetByAsync(Expression<Func<Product, bool>> predicate)
        {
            
            try
            {
                var product = await context.products.Where(predicate).FirstOrDefaultAsync();
                return product is not null ? product : null!;
            }
            catch (Exception ex)
            {
                //Log to original exception
                LogExceptions.LogException(ex);

                // Display scary-free message to the client
                throw new InvalidOperationException("Error occurred retrieving products.");
            }
        }

        public async Task<Response> UpdateAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product is null)
                {
                    return new Response(false, $"{entity.Name} not found.");
                }
                context.Entry(product).State = EntityState.Detached;
                context.products.Update(entity);
                await context.SaveChangesAsync();
                return new Response(true, $"{entity.Name} updated successfully.");
            }
            catch (Exception ex)
            {
                //Log to original exception
                LogExceptions.LogException(ex);

                // Display scary-free message to the client
                return new Response(false, "Error occurred updating existing product.");
            }
        }
    }
}
