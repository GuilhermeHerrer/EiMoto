using System.ComponentModel.DataAnnotations;

namespace EiMoto.Models;

public class Ponto
{
    public int Id { get; set; }
    [StringLength(40, ErrorMessage = "Máximo de 40 caracteres")]
    public string Bairro { get; set; }
    [Required]
    [Range(-90, 90, ErrorMessage = "Latitude inválida")]
    public double Latitude { get; set; }
    [Required]
    [Range(-180, 180, ErrorMessage = "Longitude inválida")]
    public double Longitude { get; set; }
}
