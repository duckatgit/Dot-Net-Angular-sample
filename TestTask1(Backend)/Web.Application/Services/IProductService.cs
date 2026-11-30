using Web.Application.Common.Models;
using Web.Application.Common.ViewModels.Product;
using Web.Application.Product.Command;

namespace Web.Application.Services
{
    public interface IProductService
    {
        Task<Response<List<ProductVM>>> GetAllProductssAsync();
        Task<Response<ProductVM>> GetProductsByIdAsync(string id);
        Task<Response<ProductVM>> AddUpdateProductsAsync(AddUpdateProductCommand user);
        Task<Response<string>> DeleteProductsAsync(string id);

    }
}
