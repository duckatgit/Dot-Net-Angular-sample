using MongoDB.Driver;
using Web.Application.Common.Models;
using Web.Application.Common.ViewModels.User;
using Web.Application.Services;
using Web.Application.User.Command;
using Web.Domain.Entities;
using Web.Infrastructure.DBContext;
using System.Net;
using Web.Infrastructure.Common.Constants;
using Web.Application.Common.ViewModels.Product;

namespace Web.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IMongoCollection<User> _usersCollection;

        public UserService(MongoDbContext dbcontext)
        {
            _usersCollection = dbcontext.Users;
        }

        public async Task<Response<UserVM>> AddUpdateUserAsync(AddUpdateUserCommand user)
        {
            var response = new Response<UserVM>();
            UserVM userVM = new UserVM();

            try
            {
                var existingUserWithSameName = await _usersCollection
                .Find(u => u.Name == user.Name && u.Id != user.Id && !u.IsDeleted)
                .FirstOrDefaultAsync();

                if (existingUserWithSameName != null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = $"A user with the name '{user.Name}' already exists.";
                    return response;
                }

                var existingUserWithSameEmail = await _usersCollection
                    .Find(u => u.Email == user.Email && u.Id != user.Id && !u.IsDeleted)
                    .FirstOrDefaultAsync();

                if (existingUserWithSameEmail != null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = $"A user with the email '{user.Email}' already exists.";
                    return response;
                }

                if (string.IsNullOrEmpty(user.Id))
                {
                    // Add a new user
                    User newUser = new User
                    {
                        Name = user.Name,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        Address = user.Address,
                        CreatedDate = DateTime.UtcNow,
                        IsDeleted = false
                    };

                    await _usersCollection.InsertOneAsync(newUser);

                    userVM = new UserVM
                    {
                        Id = newUser.Id,
                        Name = newUser.Name,
                        Email = newUser.Email,
                        PhoneNumber = newUser.PhoneNumber,
                        Address = newUser.Address,
                        CreatedDate = newUser.CreatedDate,
                        IsDeleted = newUser.IsDeleted
                    };
                }
                else
                {
                    // Update an existing user
                    var existingUser = await _usersCollection.Find(u => u.Id == user.Id && !u.IsDeleted).FirstOrDefaultAsync();
                    if (existingUser == null)
                    {
                        response.StatusCode = HttpStatusCode.NotFound;
                        response.Message = MessageHandler.UserNotFound;
                        return response;
                    }

                    existingUser.Name = user.Name;
                    existingUser.Email = user.Email;
                    existingUser.PhoneNumber = user.PhoneNumber;
                    existingUser.Address = user.Address;
                    existingUser.LastModifiedDate = DateTime.UtcNow;

                    var updateResult = await _usersCollection.ReplaceOneAsync(u => u.Id == existingUser.Id, existingUser);

                    if (updateResult.IsAcknowledged)
                    {
                        userVM = new UserVM
                        {
                            Id = existingUser.Id,
                            Name = existingUser.Name,
                            Email = existingUser.Email,
                            PhoneNumber = existingUser.PhoneNumber,
                            Address = existingUser.Address,
                            CreatedDate = existingUser.CreatedDate,
                            LastModifiedDate = existingUser.LastModifiedDate,
                            IsDeleted = existingUser.IsDeleted
                        };
                    }
                    else
                    {
                        response.StatusCode = HttpStatusCode.NotFound;
                        response.Message = MessageHandler.FailedToUpdateUser;
                        return response;
                    }
                }

                response.Data = userVM;
                response.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = MessageHandler.AnErrorOccured;
            }
            
            return response;
        }

        public async Task<Response<string>> DeleteUserAsync(string id)
        {
            var response = new Response<string>();

            try
            {
                var existingUser = await _usersCollection.Find(u => u.Id == id && !u.IsDeleted).FirstOrDefaultAsync();
                if (existingUser == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Message = MessageHandler.UserNotFound;
                    return response;
                }

                existingUser.IsDeleted = true;
                existingUser.LastModifiedDate = DateTime.Now;

                var updateResult = await _usersCollection.ReplaceOneAsync(u => u.Id == existingUser.Id, existingUser);

                if (updateResult.IsAcknowledged)
                {
                    response.StatusCode = HttpStatusCode.OK;
                    response.Message = MessageHandler.UserDeleted;
                }
                else
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = MessageHandler.FailedToDeleteUser;
                }

            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = MessageHandler.AnErrorOccured;
            }

            return response;
        }

        public async Task<Response<List<UserVM>>> GetAllUsersAsync()
        {
            var response = new Response<List<UserVM>>();

            try
            {
                var getUserObj = await _usersCollection.Find(x => !x.IsDeleted).ToListAsync();
                var sortedUserList = getUserObj.OrderByDescending(p => p.CreatedDate).ToList();
                if (getUserObj.Count > 0)
                {
                    var userList = sortedUserList.Select(user => new UserVM
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        Address = user.Address,
                        CreatedDate = user.CreatedDate,
                        LastModifiedDate = user.LastModifiedDate,
                        IsDeleted = user.IsDeleted
                    }).ToList();

                    response.StatusCode = HttpStatusCode.OK;
                    response.Data = userList;
                    return response;
                }

                response.StatusCode = HttpStatusCode.BadRequest;

            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = MessageHandler.AnErrorOccured;
            }

            return response;
        }

        public async Task<Response<UserVM>> GetUserByIdAsync(string id)
        {
            var response = new Response<UserVM>();
            UserVM userVM = new UserVM();

            try
            {
                var user = await _usersCollection.Find(u => u.Id == id && !u.IsDeleted).FirstOrDefaultAsync();
                if (user != null)
                {
                    userVM = new UserVM
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        Address = user.Address,
                        CreatedDate = user.CreatedDate,
                        LastModifiedDate = user.LastModifiedDate,
                        IsDeleted = user.IsDeleted
                    };

                    response.StatusCode = HttpStatusCode.OK;
                    response.Data = userVM;
                }
                else
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Message = MessageHandler.UserNotFound;
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = MessageHandler.AnErrorOccured;
            }
            
            return response;
        }

    }
}
