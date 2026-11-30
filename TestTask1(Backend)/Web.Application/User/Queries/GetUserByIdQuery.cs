using MediatR;
using Web.Application.Common.Models;
using Web.Application.Services;

namespace Web.Application.User.Queries
{
    public class GetUserByIdQuery : IRequest<Result>
    {
        public string Id { get; set; }

    }

    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result>
    {
        private readonly IUserService _userService;

        public GetUserByIdQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var getUserById = await _userService.GetUserByIdAsync(request.Id);
            if (getUserById.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Result.Success(new { Data = getUserById });
            }
            return Result.Success(new { Message = getUserById.Message });
        }
    }

}
