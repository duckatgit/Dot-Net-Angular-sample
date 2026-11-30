using MediatR;
using Web.Application.Common.Models;
using Web.Application.Services;

namespace Web.Application.User.Command
{
    public class AddUpdateUserCommand : IRequest<Result>
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }

    }

    public class AddUpdateUserCommandHandler : IRequestHandler<AddUpdateUserCommand, Result>
    {
        private readonly IUserService _userService;

        public AddUpdateUserCommandHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result> Handle(AddUpdateUserCommand request, CancellationToken cancellationToken)
        {
            var addUpdateUser = await _userService.AddUpdateUserAsync(request);
            if (addUpdateUser.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Result.Success(new { Data = addUpdateUser });
            }
            return Result.Success(new { Message = addUpdateUser.Message });
        }
    }

}
