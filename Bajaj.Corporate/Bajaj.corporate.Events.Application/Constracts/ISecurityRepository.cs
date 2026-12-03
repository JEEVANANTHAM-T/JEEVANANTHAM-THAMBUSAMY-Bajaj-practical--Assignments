using Bajaj.corporate.Events.Domain;

namespace Bajaj.corporate.Events.Application.Constracts;

public interface ISecurityRepository
{
    Task<User> AuthenticateCredentials(string userName);

}
