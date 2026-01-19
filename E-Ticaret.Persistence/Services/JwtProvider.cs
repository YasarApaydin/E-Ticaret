using E_Ticaret.Domain.Entities;
using E_Ticaret.Infrastructure.Abstractions;
using E_Ticaret.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace E_Ticaret.Persistence.Services;
    internal sealed class JwtProvider(IOptions<Jwt> jwt, IEncryptionService encryptionService) : IJwtProvider
    {




    public Task<string> CreateRefreshTokenAsync()
    {

        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return Task.FromResult(Convert.ToBase64String(randomBytes));
    }

    public   Task<string> CreateTokenAsync(AppUser appUser,string role,CancellationToken cancellationToken = default)
        {
     
            Claim[] claims = new Claim[]
            {
                new Claim("sub", appUser.Id.ToString()),
                new Claim("NameLastname",string.Join(" ",appUser.FirstName,appUser.LastName)),
                new Claim("Email",appUser.Email),
                new Claim(ClaimTypes.Role,role)
               
            };
 
        JwtSecurityToken jwtSecurityToken = new(

                issuer: jwt.Value.Issuer,
                audience: jwt.Value.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.SecretKey)), SecurityAlgorithms.HmacSha512));

            JwtSecurityTokenHandler handler = new();
            string token = handler.WriteToken(jwtSecurityToken);
            return Task.FromResult(token);
        
        }

    public string HashRefreshToken(string refreshToken)
    {
        return encryptionService.ComputeHash(refreshToken);
    }
}
