using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance.Data.DataSeed
{
    public class DataSeeding(StoreDbContext _dbContext) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                _dbContext.Database.Migrate();
            }
            #region Seeding Data
            #region Product Prand
            if (!_dbContext.ProductBrands.Any())
            {
               var brandsData = File.OpenRead(@"../Infrastructure/Persistance/Data/DataSeed/brands.json");
               var brands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(brandsData);
                if (brands != null && brands.Any())
                {
                     //foreach (var brand in brands)
                     //{
                     //     _dbContext.ProductBrands.Add(brand);
                     //}
                    await _dbContext.ProductBrands.AddRangeAsync(brands);
                    //_dbContext.SaveChanges();
                }

            }
            #endregion
            #region Product Type
            if (!_dbContext.ProductTypes.Any())
            {
                var TypeData = File.OpenRead(@"../Infrastructure/Persistance/Data/DataSeed/types.json");
                var Types = await JsonSerializer.DeserializeAsync<List<ProductType>>(TypeData);
                if (Types != null && Types.Any())
                {
            
                    await _dbContext.ProductTypes.AddRangeAsync(Types);
                }

            }
            #endregion
            #region Products
            if (!_dbContext.Products.Any())
            {
                var ProductsData = File.OpenRead(@"../Infrastructure/Persistance/Data/DataSeed/products.json");
                var Products = await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
                if (Products != null && Products.Any())
                {
                   await _dbContext.Products.AddRangeAsync(Products);
                    
                }
            }
            #endregion
            await _dbContext.SaveChangesAsync();
            #endregion
        }
    }
}
