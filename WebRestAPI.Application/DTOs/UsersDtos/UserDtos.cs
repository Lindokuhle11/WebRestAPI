using System.ComponentModel.DataAnnotations;

// defines DTOs for creating, updating, and retrieving user information in the WebRestAPI app.
// These DTOs are used to transfer data between the client and server, ensuring
// that only the necessary information is exposed and validated when creating or updating user records.

namespace WebRestAPI.Application.DTOs.UsersDTOs
{
    public class CreateUserDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class UpdateUserDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class UserResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}