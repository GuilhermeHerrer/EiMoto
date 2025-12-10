using System.ComponentModel.DataAnnotations;

namespace EiMoto.Models;

public class Onibus
{
    public int Id { get; set; }
    [Display(Name = "Placa do Ônibus")]
    [Required]
    [StringLength(7)]
    [RegularExpression("^[A-Z0-9]{7}$", ErrorMessage = "A placa deve conter apenas letras e números (7 caracteres).")]
    public string PlacaOnibus { get; set; }
    [Required]
    [Range(-90, 90, ErrorMessage = "Latitude inválida")]
    public double Latitude { get; set; }
    [Required]
    [Range(-180, 180, ErrorMessage = "Longitude inválida")]
    public double Longitude { get; set; }
    [Display(Name = "Linha atual")]
    public int LinhaId { get; set; }
    public Linha? Linha { get; set; }
}
