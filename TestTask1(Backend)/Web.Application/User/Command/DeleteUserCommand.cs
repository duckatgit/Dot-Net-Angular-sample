using MediatR;
using Web.Application.Common.Models;
using Web.Application.Services;

namespace Web.Application.User.Command
{
    public class DeleteUserCommand : IRequest<Result>
    {
        public string Id { get; set; }
    }

    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
    {
        private readonly IUserService _userService;

        public DeleteUserCommandHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var deleteUser = await _userService.DeleteUserAsync(request.Id);
            if (deleteUser.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Result.Success(new { Data = deleteUser });
            }
            return Result.Success(new { Message = deleteUser.Message });
        }
    }

}
