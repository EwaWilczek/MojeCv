using System.ComponentModel.DataAnnotations;

namespace MojeCV.Models;

public class Osoba
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Imię")]
    public string Imie { get; set; } = "";

    [Required, StringLength(50)]
    public string Nazwisko { get; set; } = "";

    [Required, StringLength(100)]
    public string Stanowisko { get; set; } = "";

    [Required, EmailAddress, StringLength(100)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = "";

    [StringLength(20)]
    public string? Telefon { get; set; }

    [StringLength(50)]
    public string? Miasto { get; set; }

    [StringLength(1000)]
    [Display(Name = "O mnie")]
    public string? OMnie { get; set; }
}