using Microsoft.AspNetCore.Identity;

namespace Esquiu3.Api.Models;

public class Usuario : IdentityUser<int>
{
    // Identity ya trae UserName, Email y PasswordHash
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTime DatteJoined { get; set; } = DateTime.UtcNow;
}
