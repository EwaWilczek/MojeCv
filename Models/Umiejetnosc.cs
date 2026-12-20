using System.ComponentModel.DataAnnotations;

namespace MojeCV.Models;

public class Umiejetnosc
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nazwa { get; set; } = "";

    [Range(1, 5)]
    [Display(Name = "Poziom (1–5)")]
    public int Poziom { get; set; }
}