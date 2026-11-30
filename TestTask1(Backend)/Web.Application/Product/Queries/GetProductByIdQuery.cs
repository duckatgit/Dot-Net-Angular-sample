using MediatR;
using Web.Application.Common.Models;
using Web.Application.Services;

namespace Web.Application.Product.Queries
{
    public class GetProductByIdQuery : IRequest<Result>
    {
        public string Id { get; set; }

    }
    
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Result>
    {
        private readonly IProductService _productService;
        public GetProductByIdQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<Result> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var getProductById = await _productService.GetProductsByIdAsync(request.Id);
            if (getProductById.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Result.Success(new { Data = getProductById });
            }
            return Result.Success(new { Message = getProductById.Message });
        }
    }

}
