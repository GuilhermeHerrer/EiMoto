using System.ComponentModel.DataAnnotations;

namespace EiMoto.Models;

public class Reclamacao
{
    public int Id { get; set; }
    [StringLength(40, ErrorMessage = "Máximo de 40 caracteres")]
    public string Assunto { get; set; }
    [Display(Name = "Descrição da Reclamação")]
    [StringLength(300, ErrorMessage = "Máximo de 300 caractéres")]
    public string Descricao { get; set; }
    [Display(Name = "Data da Reclamação")]
    public DateTime Data { get; set; }
    [Display(Name = "Escritor")]
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
