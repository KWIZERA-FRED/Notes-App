using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using NotesApi.Models;
namespace NotesApi.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config; //create a variable to reference appliaction jyson
        public TokenService(IConfiguration config) //constructor to hold the reference and store it from config
        {
            _config = config;
        }
        public string CreateToken(User user) //set up the create token interface
        {
            var claims = new List<Claim> //generate a claims list to hold user data 
            {
               new(ClaimTypes.NameIdentifier,user.Id.ToString()),
               new(ClaimTypes.Name, user.Username),
               new(ClaimTypes.Email, user.Email) 
            };
            //create an encoding of the jwt key into bytes
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:key"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    double.Parse(_config["Jwt:ExpiryMinutes"]!)),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
           
        }
    }
}