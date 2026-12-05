using System.ComponentModel.DataAnnotations;

namespace LabAsp.Controllers;

public class Author
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Podaj imię i nazwisko"), StringLength(200)]
    public string Name { get; set; } = "";
}
