using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos
{
    public record CreateUserDto
    {
        [Required] string Username { get; set; } = string.Empty;
        [Required] string PasswordHash { get; set;} = string.Empty;
        [Required] string Email { get; set; } = string.Empty;
    }
}
