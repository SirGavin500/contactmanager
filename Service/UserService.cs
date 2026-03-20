using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using isaiahwalkthrough.Context;
using isaiahwalkthrough.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace isaiahwalkthrough.Service;

public class UserService
{
    private readonly DataContext _context;
    private readonly IConfiguration _config;

    public UserService(DataContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<bool> Register(UserDTO user)
    {
        if (await _context.Users.AnyAsync(u => u.Username == user.Username))
            return false;

        var password = HashPassword(user.Password);

        var newUser = new UserModel
        {
            Username = user.Username,
            Salt = password.Salt,
            Hash = password.Hash
        };

        _context.Users.Add(newUser);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<string?> Login(UserDTO user)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == user.Username);

        if (existingUser == null) return null;

        if (!VerifyPassword(user.Password, existingUser.Salt, existingUser.Hash))
            return null;

        return GenerateJWT(existingUser);
    }

    private static PasswordDTO HashPassword(string password)
    {
        byte[] saltBytes = RandomNumberGenerator.GetBytes(64);
        string salt = Convert.ToBase64String(saltBytes);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 310000, HashAlgorithmName.SHA256);
        string hash = Convert.ToBase64String(pbkdf2.GetBytes(32));

        return new PasswordDTO { Salt = salt, Hash = hash };
    }

    private static bool VerifyPassword(string password, string salt, string hash)
    {
        byte[] saltBytes = Convert.FromBase64String(salt);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 310000, HashAlgorithmName.SHA256);
        string checkHash = Convert.ToBase64String(pbkdf2.GetBytes(32));
        return checkHash == hash;
    }

    private string GenerateJWT(UserModel user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username!)
        };

        var token = new JwtSecurityToken(
            issuer: "ContactManagerAPI",
            audience: "ContactManagerAPI",
            claims: claims,
            expires: DateTime.Now.AddMinutes(60),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}