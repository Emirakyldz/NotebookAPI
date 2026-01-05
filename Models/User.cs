using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NotebookAPI.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}
