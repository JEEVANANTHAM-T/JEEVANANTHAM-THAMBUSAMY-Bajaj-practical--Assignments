using Bajaj.corporate.Events.Application.Constracts;
using Bajaj.corporate.Events.Dal;
using Bajaj.corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.corporate.Events.Infrastructure;

public class SecurityRepository(PoDbContext _dbContext) : ISecurityRepository
{
    //public async Task<User> AuthenticateCredentials(string userName)
    //{
    //    var loggedInUser = from authUser in _dbContext.Users
    //                       where authUser.UserName == userName
    //                       select authUser;

    //    return await loggedInUser.SingleOrDefaultAsync();
    //    }

    public async Task<User> AuthenticateCredentials(string userName)
    {

        return await _dbContext.Users.Include(user => user.Role).SingleOrDefaultAsync(u => u.UserName == userName);

    }

}

