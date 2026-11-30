using Web.Application.Common.Models;
using Web.Application.Common.ViewModels.User;
using Web.Application.User.Command;

namespace Web.Application.Services
{
    public interface IUserService
    {
        Task<Response<List<UserVM>>> GetAllUsersAsync();
        Task<Response<UserVM>> GetUserByIdAsync(string id);
        Task<Response<UserVM>> AddUpdateUserAsync(AddUpdateUserCommand user);
        Task<Response<string>> DeleteUserAsync(string id);

    }
}
