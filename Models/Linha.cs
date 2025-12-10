using System.ComponentModel.DataAnnotations;

namespace EiMoto.Models;

public class Linha
{
    public int Id { get; set; }
    [Display(Name = "Nome da Linha")]
    [Required]
    [StringLength(40, ErrorMessage = "Máximo de 40 caracteres")]
    public string Nome { get; set; }
    [Required]
    [StringLength(100, ErrorMessage = "Máximo de 100 caracteres")]
    [Display(Name = "Descrição da Linha")]
    public string Descricao { get; set; }
    [Display(Name = "Horário de Começo")]
    public TimeOnly HorarioInicio { get; set; }
    [Display(Name = "Horário de Fim")]
    public TimeOnly HorarioFim { get; set; }
}
