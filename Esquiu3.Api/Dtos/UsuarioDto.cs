using System.ComponentModel.DataAnnotations;

namespace Esquiu3.Api.Dtos;

public record RegistroDto(
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password,
    string? Username = null,
    string? FirstName = null,
    string? LastName = null);

public record LoginDto(
    [Required] string Email,
    [Required] string Password);

public record UsuarioDto(
    int Id, string Username, string FirstName, string LastName, string Email,
    int? Rol, string? RolNombre, DateTime DateJoined);