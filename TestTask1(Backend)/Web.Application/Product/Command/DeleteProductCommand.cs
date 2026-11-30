using MediatR;
using Web.Application.Common.Models;
using Web.Application.Services;

namespace Web.Application.Product.Command
{
    public class DeleteProductCommand : IRequest<Result>
    {
        public string Id { get; set; }

    }

    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
    {
        private readonly IProductService _productService;
        public DeleteProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var deleteProduct = await _productService.DeleteProductsAsync(request.Id);
            if (deleteProduct.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Result.Success(new { Data = deleteProduct });
            }
            return Result.Success(new { Message = deleteProduct.Message });
        }
    }

}
