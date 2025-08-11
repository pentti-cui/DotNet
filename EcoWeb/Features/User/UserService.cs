using System;
using EcoWeb.Features.User.Dto;

namespace EcoWeb.Features.User;

public class UserService : IUserService
{
    public Task<UserResponse> CreateUser(UserRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteUser(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<UserResponse> GetUser(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<UserResponse> GetUser(string UserName, string Password)
    {
        throw new NotImplementedException();
    }

    public Task<UserResponse> GetUser(string Email)
    {
        throw new NotImplementedException();
    }

    public Task<UserResponse> UpdateUser(Guid id, UserRequest request)
    {
        throw new NotImplementedException();
    }
}
