using Brud_Application.Server.Data;
using Brud_Application.Server.Models.DTOs;
using Brud_Application.Server.Models.Entities;
using Brud_Application.Server.Services.Interfaces;
using Brud_Application.Server.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
namespace Brud_Application.Server.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProductDetailsDto> AddProductAsync(ProductDetailsDto product)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            if(string.IsNullOrWhiteSpace(product.Pro_name))
            {
                throw new ArgumentException("Name is required");
            }
            if (string.IsNullOrWhiteSpace(product.description))
            {
                throw new ArgumentException("Description is required");
            }
            if (product.Sizes.Count == 0)
            {
                throw new ArgumentException("no sizes are added, at least add one size");
            }
            foreach(var s in product.Sizes)
            {
                if(s.price == 0)
                {
                    throw new ArgumentException("price cannot be 0 or Empty");
                }
                if (s.quantity == 0)
                {
                    throw new ArgumentException("quantity cannot be 0 or Empty");
                }
                if (string.IsNullOrWhiteSpace(s.size))
                {
                    throw new ArgumentException("size is required");
                }
            }
            try
            {
                var prod = new Products { Pro_name = product.Pro_name, description = product.description, Sizes = new List<ProductSizes>() };

                _context.Products.Add(prod);

                await _context.SaveChangesAsync();

                foreach (var s in product.Sizes)
                {
                    var size = new ProductSizes
                    {
                        ProductId = prod.Pro_id,
                        size = s.size,
                        price = s.price,
                        quantity = s.quantity
                    };
                    _context.productSizes.Add(size);
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return await GetProductAsync(prod.Pro_id);
            }
            catch(Exception ex)
            {
                throw new Exception("product cannot be added", ex);
            }
        }
        public async Task<ProductDetailsDto> GetProductAsync(int id)
        {
            var product = await _context.Products
            .Include(p => p.Sizes)
            .FirstOrDefaultAsync(p => p.Pro_id == id);
            if (product == null)
            {
                throw new ArgumentException("Product not insterted");
            }
            return new ProductDetailsDto
            {
                Pro_name = product.Pro_name,
                description = product.description,
                Sizes = product.Sizes?.Select(s => new ProductSizesDto
                {
                    price = s.price,
                    size = s.size,
                    quantity = s.quantity
                }).ToList() ?? new List<ProductSizesDto>()
            };
        }

        public async Task<ProductSizesDto> AddSizesAsync(int id, ProductSizesDto size)
        {
            var product = await _context.Products.FindAsync(id);
            if(product == null)
            {
                throw new ArgumentException("product in not found");
            }
            try
            {
                var newSize = new ProductSizes
                {
                    ProductId = product.Pro_id,
                    price = size.price,
                    size = size.size,
                    quantity = size.quantity
                };
                _context.productSizes.Add(newSize);
                await _context.SaveChangesAsync();
                return new ProductSizesDto { size = newSize.size , price = newSize.price, quantity = newSize.quantity};
            }
            catch(Exception ex)
            {
                throw new Exception("new size cannot be added", ex);
            }

        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products
            .Include(p => p.Sizes)
            .FirstOrDefaultAsync(p => p.Pro_id == id);
            if (product == null)
            {
                return false;
            }

            try
            {
                _context.productSizes.RemoveRange(product.Sizes);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("product cannot be deleted", ex);
            }
        }

        public async Task<bool> DeleteSizeAsync(int id, int sizeId)
        {
            var size = await _context.productSizes
            .FirstOrDefaultAsync(ps => ps.SizeId == sizeId && ps.ProductId == id);
            if (size == null)
            {
                return false;
            }
            try
            {
                _context.productSizes.Remove(size);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("product cannot be deleted", ex);
            }
        }
        public async Task<ProductDetailsDto> UpdateProductAsync(int id, ProductDetailsDto product)
        {
            var existingProduct = await _context.Products.FindAsync(id);
            if(existingProduct == null)
            {
                throw new ArgumentException("product is not found");
            }
            try
            {
                if(string.IsNullOrWhiteSpace(product.Pro_name))
                {
                    existingProduct.Pro_name = product.Pro_name;
                }
                if(string.IsNullOrWhiteSpace(product.description))
                {
                    existingProduct.description = product.description;
                }

                await _context.SaveChangesAsync();
                return new ProductDetailsDto
                {
                    Pro_name = existingProduct.Pro_name,
                    description = existingProduct.description
                };
            }
            catch(Exception ex)
            {
                throw new Exception("product cannot be updated", ex);
            }
        }

        public async Task<ProductSizesDto> UpdateSizeAsync(int id, ProductSizesDto size)
        {
            var existingSize = await _context.productSizes
           .FirstOrDefaultAsync(ps => ps.SizeId == id);

            if (existingSize == null)
            {
                throw new KeyNotFoundException($"Size with ID {id} not found");
            }
            try
            {
                if(size.size != null)
                {
                    existingSize.size = size.size;
                }
                if(size.quantity != 0)
                {
                    existingSize.quantity = size.quantity;
                }
                if(size.price != 0)
                {
                    existingSize.price = size.price;
                }
                await _context.SaveChangesAsync();
                return new ProductSizesDto {size = existingSize.size, price = existingSize.price, quantity = existingSize.quantity };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating size: {ex.Message}", ex);
            }

        }

        public async Task<List<ProductDetailsDto>> GetListOfProducts()
        {
                var products = await _context.Products
                .Include(p => p.Sizes)
                .OrderBy(p => p.Pro_name)
                .ToListAsync();
            if(products == null)
            {
                throw new ArgumentException("No products found");
            }
            try
            {
                var productDtos = products.Select(p => new ProductDetailsDto
                {
                    Pro_name = p.Pro_name,
                    description = p.description,
                    Sizes = p.Sizes.Select(s => new ProductSizesDto
                    {
                        size = s.size,
                        price = s.price,
                        quantity = s.quantity
                    }).ToList()
                }).ToList();

                return productDtos;
            }
            catch(Exception ex)
            {
                throw new Exception("there is no products", ex);
            }
        }

        public async Task<List<ProductSizesDto>> GetListOfProductSizes(int id)
        {
                var sizes = await _context.productSizes
                   .Where(ps => ps.ProductId == id)
                   .OrderBy(ps => ps.size)
                   .ToListAsync();

            if(sizes == null)
            {
                throw new ArgumentException("product is not found");
            }
            try
            {
                return sizes.Select(s => new ProductSizesDto
                {
                    size = s.size,
                    price = s.price,
                    quantity = s.quantity
                }).ToList();
            }
            catch(Exception ex)
            {
                throw new Exception("there are no sizes for this products");
            }
        }


        public async Task<ProductSizesDto> GetSize(int id)
        {
            var size = await _context.productSizes
       .FirstOrDefaultAsync(ps => ps.SizeId == id);

            if (size == null)
            {
                throw new KeyNotFoundException($"Size with ID {id} not found");
            }
            try
            {
                return new ProductSizesDto
                {
                    size = size.size,
                    price = size.price,
                    quantity = size.quantity
                };
            }
            catch(Exception ex)
            {
                throw new Exception("there is no size", ex);
            }
        }


    }
}
