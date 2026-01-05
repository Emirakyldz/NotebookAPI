using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NotebookAPI.DTOs;

public class UserDto
{
    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class NoteDto
{
    [Required]
    public string Content { get; set; } = string.Empty;
}
