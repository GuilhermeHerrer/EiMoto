using System.ComponentModel.DataAnnotations;

namespace EiMoto.Enums;

public enum FormaPagamento
{
    Pix = 1,
    [Display(Name = "Cartão de Crédito")]
    CartaoCredito = 2,
    [Display(Name = "Cartão de Débito")]
    CartaoDebito = 3,
}
