using Microsoft.AspNetCore.Identity;

namespace Esquiu3.Api.Models;

public class Rol : IdentityRole<int>
{
    public string Descripcion { get; set; } = "";
}
