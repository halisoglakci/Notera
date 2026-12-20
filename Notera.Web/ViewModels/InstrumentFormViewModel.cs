using System.ComponentModel.DataAnnotations;

namespace Notera.Web.ViewModels;

public class InstrumentFormViewModel
{
    [Required(ErrorMessage = "Enstrüman adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Enstrüman adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Enstrüman Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [StringLength(300, ErrorMessage = "Görsel yolu en fazla 300 karakter olabilir.")]
    [Display(Name = "Görsel URL")]
    public string? ImageUrl { get; set; }
}