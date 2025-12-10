using System.ComponentModel.DataAnnotations;

namespace EiMoto.Models;

public class Usuario
{
    public int Id { get; set; }
    [Display(Name = "Nome do Usuário")]
    public string Nome { get; set; }
    [Display(Name = "E-Mail")]
    [StringLength(4, ErrorMessage = "Máximo de 30 caractéres")]
    public string Email { get; set; }
    [Required]
    [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Informe apenas números (10 ou 11 dígitos)")]
    public string Telefone { get; set; }
    public string Senha { get; set; }
    [Display(Name = "Número do Cartão de Transporte")]
    [StringLength(4, ErrorMessage = "Máximo de 4 caracteres")]
    public int NumeroCartaoTransporte { get; set; }
}
