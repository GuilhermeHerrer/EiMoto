using System.ComponentModel.DataAnnotations;
using EiMoto.Enums;

namespace EiMoto.Models;

public class Pagamento
{
    public int Id { get; set; }
    [Display(Name = "Valor do Pagamento")]
    public decimal Valor { get; set; }
    [Display(Name = "Data de Pagamento")]
    public DateTime Data { get; set; }
    [Display(Name = "Forma de Pagamento")]
    public FormaPagamento FormaPagamento { get; set; }
    [Display(Name = "Pagador")]
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
