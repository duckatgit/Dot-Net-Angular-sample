using MongoDB.Driver;
using System.Net;
using Web.Application.Common.Models;
using Web.Application.Common.ViewModels.Product;
using Web.Application.Product.Command;
using Web.Application.Services;
using Web.Domain.Entities;
using Web.Infrastructure.Common.Constants;
using Web.Infrastructure.DBContext;

namespace Web.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IMongoCollection<Product> _productsCollection;
        
        public ProductService(MongoDbContext dbcontext)
        {
            _productsCollection = dbcontext.Products;
        }

        public async Task<Response<ProductVM>> AddUpdateProductsAsync(AddUpdateProductCommand product)
        {
            var response = new Response<ProductVM>();
            ProductVM productVM = new ProductVM();

            try
            {
                // Check for existing product with the same name
                var existingProductWithSameName = await _productsCollection
                    .Find(p => p.ProductName == product.ProductName && p.Id != product.Id && !p.IsDeleted)
                    .FirstOrDefaultAsync();

                if (existingProductWithSameName != null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = $"A product with the name '{product.ProductName}' already exists.";
                    return response;
                }

                if (string.IsNullOrEmpty(product.Id))
                {
                    // Add a new product
                    Product newProduct = new Product
                    {
                        ProductName = product.ProductName,
                        Description = product.Description,
                        Price = product.Price,
                        CreatedDate = DateTime.UtcNow,
                        IsDeleted = false
                    };

                    await _productsCollection.InsertOneAsync(newProduct);

                    productVM = new ProductVM
                    {
                        Id = newProduct.Id,
                        ProductName = newProduct.ProductName,
                        Description = newProduct.Description,
                        Price = newProduct.Price,
                        CreatedDate = newProduct.CreatedDate,
                        IsDeleted = newProduct.IsDeleted
                    };
                }
                else
                {
                    // Update an existing product
                    var existingProduct = await _productsCollection
                        .Find(p => p.Id == product.Id && !p.IsDeleted)
                        .FirstOrDefaultAsync();

                    if (existingProduct == null)
                    {
                        response.StatusCode = HttpStatusCode.NotFound;
                        response.Message = MessageHandler.ProductNotFound;
                        return response;
                    }

                    existingProduct.ProductName = product.ProductName;
                    existingProduct.Description = product.Description;
                    existingProduct.Price = product.Price;
                    existingProduct.LastModifiedDate = DateTime.UtcNow;

                    var updateResult = await _productsCollection.ReplaceOneAsync(p => p.Id == existingProduct.Id, existingProduct);

                    if (updateResult.IsAcknowledged)
                    {
                        productVM = new ProductVM
                        {
                            Id = existingProduct.Id,
                            ProductName = existingProduct.ProductName,
                            Description = existingProduct.Description,
                            Price = existingProduct.Price,
                            CreatedDate = existingProduct.CreatedDate,
                            LastModifiedDate = existingProduct.LastModifiedDate,
                            IsDeleted = existingProduct.IsDeleted
                        };
                    }
                    else
                    {
                        response.StatusCode = HttpStatusCode.BadRequest;
                        response.Message = MessageHandler.FailedToUpdateProduct;
                        return response;
                    }
                }

                response.Data = productVM;
                response.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = MessageHandler.AnErrorOccured;
            }

            return response;

        }

        public async Task<Response<string>> DeleteProductsAsync(string id)
        {
            var response = new Response<string>();

            try
            {
                var existingProduct = await _productsCollection.Find(p => p.Id == id && !p.IsDeleted).FirstOrDefaultAsync();
                if (existingProduct == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Message = MessageHandler.ProductNotFound;
                    return response;
                }

                existingProduct.IsDeleted = true;
                existingProduct.LastModifiedDate = DateTime.UtcNow;

                var updateResult = await _productsCollection.ReplaceOneAsync(p => p.Id == existingProduct.Id, existingProduct);
                if (updateResult.IsAcknowledged)
                {
                    response.StatusCode = HttpStatusCode.OK;
                    response.Message = MessageHandler.ProductDeleted;
                }
                else
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = MessageHandler.FailedToDeleteProduct;
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = MessageHandler.AnErrorOccured;
            }
            
            return response;
        }

        public async Task<Response<List<ProductVM>>> GetAllProductssAsync()
        {
            var response = new Response<List<ProductVM>>();

            try
            {
                var productList = await _productsCollection.Find(p => !p.IsDeleted).ToListAsync();
                var sortedProductList = productList.OrderByDescending(p => p.CreatedDate).ToList();

                if (sortedProductList.Count > 0)
                {
                    var productsVMList = sortedProductList.Select(product => new ProductVM
                    {
                        Id = product.Id,
                        ProductName = product.ProductName,
                        Description = product.Description,
                        Price = product.Price,
                        CreatedDate = product.CreatedDate,
                        LastModifiedDate = product.LastModifiedDate,
                        IsDeleted = product.IsDeleted
                    }).ToList();

                    response.StatusCode = HttpStatusCode.OK;
                    response.Data = productsVMList;
                    return response;
                }

                response.StatusCode = HttpStatusCode.BadRequest;
                response.Message = MessageHandler.ProductNotFound;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = MessageHandler.AnErrorOccured;
            }
            
            return response;
        }

        public async Task<Response<ProductVM>> GetProductsByIdAsync(string id)
        {
            var response = new Response<ProductVM>();
            ProductVM productVM = new ProductVM();

            try
            {
                var product = await _productsCollection.Find(p => p.Id == id && !p.IsDeleted).FirstOrDefaultAsync();
                if (product != null)
                {
                    productVM = new ProductVM
                    {
                        Id = product.Id,
                        ProductName = product.ProductName,
                        Description = product.Description,
                        Price = product.Price,
                        CreatedDate = product.CreatedDate,
                        LastModifiedDate = product.LastModifiedDate,
                        IsDeleted = product.IsDeleted
                    };

                    response.StatusCode = HttpStatusCode.OK;
                    response.Data = productVM;
                }
                else
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Message = MessageHandler.ProductNotFound;
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = MessageHandler.AnErrorOccured;
            }
            
            return response;
        }
    }
}
