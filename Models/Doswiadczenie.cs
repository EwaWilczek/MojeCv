using System.ComponentModel.DataAnnotations;

namespace MojeCV.Models;

public class Doswiadczenie
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Stanowisko { get; set; } = "";

    [Required, StringLength(100)]
    public string Firma { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Data od")]
    public DateTime DataOd { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data do")]
    public DateTime? DataDo { get; set; }   // null = nadal pracuję

    [StringLength(1000)]
    public string? Opis { get; set; }
}