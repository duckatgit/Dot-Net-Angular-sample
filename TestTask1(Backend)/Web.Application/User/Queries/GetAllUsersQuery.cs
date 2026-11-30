using MediatR;
using Web.Application.Common.Models;
using Web.Application.Services;

namespace Web.Application.User.Queries
{
    public class GetAllUsersQuery : IRequest<Result>
    {
    }

    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result>
    {
        private readonly IUserService _userService;

        public GetAllUsersQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var getAllUser = await _userService.GetAllUsersAsync();
            if(getAllUser.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Result.Success(new { Data = getAllUser });
            }
            return Result.Success(new { Data = getAllUser });
        }
    }

}
