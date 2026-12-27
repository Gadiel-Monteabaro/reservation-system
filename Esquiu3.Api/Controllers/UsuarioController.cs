using Esquiu3.Api.Dtos;
using Esquiu3.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Esquiu3.Api.Controllers;

[ApiController]
[Route("api/v1/usuarios")]
public class UsuariosController(
    UserManager<Usuario> users, SignInManager<Usuario> signIn, RoleManager<Rol> roles)
    : ControllerBase
{
    [HttpPost("registro")]
    public async Task<IActionResult> Registro(RegistroDto dto)
    {
        var user = new Usuario
        {
            // igual que tu validate(): sin username, se usa el email
            UserName = string.IsNullOrWhiteSpace(dto.Username) ? dto.Email : dto.Username,
            Email = dto.Email,
            FirstName = dto.FirstName ?? "",
            LastName = dto.LastName ?? "",
        };

        var result = await users.CreateAsync(user, dto.Password);   // hashea la contraseña
        if (!result.Succeeded)
            return BadRequest(result.Errors
                .GroupBy(e => Campo(e.Code))
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray()));

        await users.AddToRoleAsync(user, "Cliente");                // todo registro público = Cliente
        return StatusCode(201, await ToDto(user));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);         // no distingue mayúsculas
        if (user is null ||
            !(await signIn.CheckPasswordSignInAsync(user, dto.Password, false)).Succeeded)
            return BadRequest(new { non_field_errors = new[] { "Credenciales inválidas. Verifique su correo y contraseña." } });

        if (!user.IsActive)
            return BadRequest(new { non_field_errors = new[] { "Esta cuenta de usuario se encuentra inactiva." } });

        await signIn.SignInAsync(user, isPersistent: true);  // equivale a login(request, usuario)
        return Ok(new { mensaje = "Inicio de sesión exitoso", usuario = await ToDto(user) });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return NoContent();   // 204, como tu LogoutView
    }

    // Extra para probar: "¿quién soy?". Después lo usa el Angular para saber si hay sesión activa
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UsuarioDto>> Me()
    {
        var user = await users.GetUserAsync(User);
        return user is null ? Unauthorized() : await ToDto(user);
    }

    private async Task<UsuarioDto> ToDto(Usuario u)
    {
        var rolNombre = (await users.GetRolesAsync(u)).FirstOrDefault();
        var rolId = rolNombre is null ? (int?)null : (await roles.FindByNameAsync(rolNombre))?.Id;
        return new(u.Id, u.UserName!, u.FirstName, u.LastName, u.Email!, rolId, rolNombre, u.DateJoined);
    }

    // Para que los errores tengan la forma de DRF: { "email": ["..."] }
    private static string Campo(string code) => code switch
    {
        "DuplicateEmail" or "InvalidEmail" => "email",
        "DuplicateUserName" or "InvalidUserName" => "username",
        _ when code.StartsWith("Password") => "password",
        _ => "non_field_errors",
    };
}