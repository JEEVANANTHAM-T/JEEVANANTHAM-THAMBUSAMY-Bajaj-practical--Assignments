//using Bajaj.corporate.Events.Application.Constracts;
//using Bajaj.corporate.Events.Application.Service;
//using Bajaj.corporate.Events.Domain;
//using Bajaj.corporate.Events.Domain.VM;

//namespace Bajaj.Corporate.Events.Application.Services;

//public class SecurityService(ISecurityRepository _securityRepository,RolesService _roleService)
//{

//    public async Task<AuthenticationResponse> AuthenticateCredentials(User user)
//    {
//        var existingUser = await _securityRepository.AuthenticateCredentials(user.UserName);
//        if (existingUser != null)
//        {
//            bool isUser = BCrypt.Net.BCrypt.Verify(user.Password, existingUser.Password);
//            if (isUser == true)
//            {
//                string roleName = (await _roleService.GetRoleDetailsAsync(existingUser.RoleId)).RoleName;
//                return new AuthenticationResponse()
//                {
//                    IsAuthenticated = true,
//                    UserName = user.UserName,
//                    AuthToken = "dummy-token",
//                    Role = roleName,
//                    message = "You have logged in successfully!"
//                };
//            }
//        }
//        return new AuthenticationResponse()
//        {
//            IsAuthenticated = false,
//            message = "Login Failed! Please check your credentials!"
//        };
//    }

//}


using Bajaj.corporate.Events.Application.Constracts;
using Bajaj.corporate.Events.Domain;
using Bajaj.corporate.Events.Domain.VM;

public class SecurityService(ISecurityRepository _securityRepository,ITokenGenerator _tokenGenerator)
{
    public async Task<AuthenticationResponse> AuthenticateCredentials(User user)
    {
        var existingUser = await _securityRepository.AuthenticateCredentials(user.UserName);
        if (existingUser != null)
        {
            bool isUser = BCrypt.Net.BCrypt.Verify(user.Password, existingUser.Password);
            if (isUser == true)
            {
                return new AuthenticationResponse()
                {
                    IsAuthenticated = true,
                    UserName = existingUser.UserName,
                    AuthToken = _tokenGenerator.GenerateToken(existingUser),
                    Role = existingUser.Role.RoleName,
                    message = "You have logged in successfully!"
                };
            }
        }
        return new AuthenticationResponse()
        {
            IsAuthenticated = false,
            message = "Login Failed! Please check your credentials!"
        };
    }
}
