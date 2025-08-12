using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;
using MongoDB.Driver.Core.Authentication;
using RetoSeguridadConsole.Models;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace RetoSeguridadConsole
{
	public static class JwtHelper
	{
		public static string GenerateToken(string username, string secret)
		{
			var tokenHandler = new JwtSecurityTokenHandler();
			var key = Encoding.ASCII.GetBytes(secret);

			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, username) }),
				Expires = DateTime.UtcNow.AddHours(1),
				SigningCredentials = new SigningCredentials(
					new SymmetricSecurityKey(key),
					SecurityAlgorithms.HmacSha256Signature)
			};

			var token = tokenHandler.CreateToken(tokenDescriptor);
			return tokenHandler.WriteToken(token);
		}
	}
	public static class ApiStarter
    {
        public static void Start(MongoClient client)
        {
            var builder = WebApplication.CreateBuilder();
            var app = builder.Build();

            app.MapGet("/users", () =>
            {
            var db = client.GetDatabase("retodb");
            var users = db.GetCollection<User>("users").Find(_ => true).ToList().Select(u => new UserDTO { Username = u.Username, Roles = u.Roles}).ToList();
            return users;
            });

            app.MapPost("/login", (User incoming) =>
            {
                var db = client.GetDatabase("retodb");
                var u = db.GetCollection<User>("users").Find(x => x.Username == incoming.Username).FirstOrDefault();
                
                if (u == null || !BCrypt.Net.BCrypt.Verify(incoming.Password, u.Password)) 
                    return Results.Unauthorized();
                var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET");
                var token = JwtHelper.GenerateToken(u.Username, jwtSecret);
                return Results.Ok(new { token });
            });

            app.Run("http://localhost:5000");
        }
    }
}
