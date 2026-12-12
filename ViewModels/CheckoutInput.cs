using System.ComponentModel.DataAnnotations;
using mashtalweb.Models;

namespace mashtalweb.ViewModels;

public sealed class CheckoutInput
{
    [Required(ErrorMessage = "اكتب الاسم")]
    [StringLength(160, ErrorMessage = "الاسم طويل جداً")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "اكتب رقم الهاتف")]
    [RegularExpression(@"^\+?[0-9\s()\-]{7,24}$", ErrorMessage = "اكتب رقم هاتف صحيح")]
    public string CustomerPhone { get; set; } = "";
}

public sealed record CartLineViewModel(Product Product, int Quantity)
{
    public decimal LineTotal => Product.Price * Quantity;
}
