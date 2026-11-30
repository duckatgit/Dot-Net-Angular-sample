using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web.Application.Product.Command;
using Web.Application.Product.Queries;
using Web.Application.User.Command;
using Web.Application.User.Queries;

namespace Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;
        
        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add-update-product")]
        public async Task<IActionResult> AddUpdateUser([FromBody] AddUpdateProductCommand command)
        {
            var response = await _mediator.Send(command);
            return response.success ? Ok(response) : BadRequest(response);
        }

        [HttpGet("get-product-by-id")]
        public async Task<IActionResult> GetUserById([FromQuery] string id)
        {
            GetProductByIdQuery query = new GetProductByIdQuery() { Id = id };
            var response = await _mediator.Send(query);
            return response.success ? Ok(response) : NotFound(response);
        }

        [HttpGet("get-all-products")]
        public async Task<IActionResult> GetAllUsers()
        {
            GetAllProductsQuery query = new GetAllProductsQuery();
            var response = await _mediator.Send(query);
            return response.success != false ? Ok(response) : BadRequest(response);
        }

        [HttpDelete("delete-product")]
        public async Task<IActionResult> DeleteUser([FromQuery] string id)
        {
            DeleteProductCommand command = new DeleteProductCommand() { Id = id };
            var response = await _mediator.Send(command);
            return response.success ? Ok(response) : BadRequest(response);
        }

    }
}
