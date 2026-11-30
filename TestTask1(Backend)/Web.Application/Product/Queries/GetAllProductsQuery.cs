using MediatR;
using Web.Application.Common.Models;
using Web.Application.Services;

namespace Web.Application.Product.Queries
{
    public class GetAllProductsQuery : IRequest<Result>
    {
    }

    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result>
    {
        private readonly IProductService _productService;
        public GetAllProductsQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<Result> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var getAllProducts = await _productService.GetAllProductssAsync();
            if (getAllProducts.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Result.Success(new { Data = getAllProducts });
            }
            return Result.Success(new { Data = getAllProducts });
        }
    }

}
