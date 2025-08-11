using System;
using EcoWeb.Data;
using EcoWeb.Shared;
using Microsoft.EntityFrameworkCore;

namespace EcoWeb.Features.User;

public class UserRepository : BaseRepository<User>
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }
    public async Task<User?> GetUserById(Guid id)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Id.Equals(id));
    }
    public async Task<User?> GetUserByUserNameAndPassword(string username, string password)
    {
        return await _dbSet.FirstOrDefaultAsync(
            user
            => (user.UserName.Equals(username))
            && (user.Password.Equals(password)));
    }


}
