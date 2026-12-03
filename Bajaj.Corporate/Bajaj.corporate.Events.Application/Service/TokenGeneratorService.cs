using Bajaj.corporate.Events.Application.Constracts;
using Bajaj.corporate.Events.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Bajaj.corporate.Events.Application.Service;

public class TokenGeneratorService : ITokenGenerator
{
    private readonly SymmetricSecurityKey _key;

    public TokenGeneratorService(IConfiguration _config)
    {
        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["BajajJWT:Secret"]));
    }
    public string GenerateToken(User user)
    {
        var claims = new List<Claim>()
        {
          new Claim(JwtRegisteredClaimNames.Email,user.UserName),
           new Claim(ClaimTypes.Role, user.Role.RoleName)

        };
        var credentials = new SigningCredentials(_key,SecurityAlgorithms.HmacSha512Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        { 
           Subject = new ClaimsIdentity(claims),
           Expires = DateTime.Now.AddMinutes(60),
           SigningCredentials= credentials
        
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);

    }


}
