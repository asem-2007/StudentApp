using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Аты-жөні міндетті")]
    [StringLength(100, ErrorMessage = "Ең көбі 100 таңба")]
    [Display(Name = "Аты-жөні")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандық міндетті")]
    [StringLength(100, ErrorMessage = "Ең көбі 100 таңба")]
    [Display(Name = "Мамандық")]
    public string Major { get; set; } = string.Empty;

    [Range(1, 6, ErrorMessage = "Курс 1 мен 6 аралығында болуы керек")]
    [Display(Name = "Курс")]
    public int Course { get; set; } = 1;

    [EmailAddress(ErrorMessage = "Email форматы дұрыс емес")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Сурет")]
    public string? PhotoPath { get; set; }
}
