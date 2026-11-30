using MediatR;
using Web.Application.Common.Models;
using Web.Application.Services;

namespace Web.Application.Product.Command
{
    public class AddUpdateProductCommand : IRequest<Result>
    {
        public string? Id { get; set; }
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }

    }

    public class AddUpdateProductCommandHandler : IRequestHandler<AddUpdateProductCommand, Result>
    {
        private readonly IProductService _productService;
        public AddUpdateProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<Result> Handle(AddUpdateProductCommand request, CancellationToken cancellationToken)
        {
            var addUpdateProduct = await _productService.AddUpdateProductsAsync(request);
            if (addUpdateProduct.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Result.Success(new { Data = addUpdateProduct });
            }
            return Result.Success(new { Message = addUpdateProduct.Message });
        }
    }

}
