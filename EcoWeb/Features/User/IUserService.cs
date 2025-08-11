using System;
using EcoWeb.Features.User.Dto;

namespace EcoWeb.Features.User;

public interface IUserService
{
    public Task<UserResponse> GetUser(Guid id);
    public Task<UserResponse> GetUser(string UserName, string Password);
    public Task<UserResponse> GetUser(string Email);
    public Task<UserResponse> CreateUser(UserRequest request);
    public Task<UserResponse> UpdateUser(Guid id, UserRequest request);
    public Task<bool> DeleteUser(Guid id);

}
