using MediatR;
using Microsoft.AspNetCore.Mvc;
using Web.Application.User.Command;
using Web.Application.User.Queries;

namespace Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add-update-user")]
        public async Task<IActionResult> AddUpdateUser([FromBody] AddUpdateUserCommand command)
        {
            var response = await _mediator.Send(command);
            return response.success ? Ok(response) : BadRequest(response);
        }

        [HttpGet("get-user-by-id")]
        public async Task<IActionResult> GetUserById([FromQuery] string id)
        {
            GetUserByIdQuery query = new GetUserByIdQuery() { Id = id };
            var response = await _mediator.Send(query);
            return response.success ? Ok(response) : NotFound(response);
        }

        [HttpGet("get-all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            GetAllUsersQuery query = new GetAllUsersQuery();
            var response = await _mediator.Send(query);
            return response.success != false ? Ok(response) : BadRequest(response);
        }

        [HttpDelete("delete-user")]
        public async Task<IActionResult> DeleteUser([FromQuery] string id)
        { 
            DeleteUserCommand command = new DeleteUserCommand() { Id = id };
            var response = await _mediator.Send(command);
            return response.success ? Ok(response) : BadRequest(response);
        }

    }
}
