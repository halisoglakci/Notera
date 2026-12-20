using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Notera.Web.ViewModels;

public class NoteFormViewModel
{
    [Required(ErrorMessage = "Şarkı seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir şarkı seçiniz.")]
    [Display(Name = "Şarkı")]
    public int SongId { get; set; }

    [Required(ErrorMessage = "Enstrüman seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir enstrüman seçiniz.")]
    [Display(Name = "Enstrüman")]
    public int InstrumentId { get; set; }

    [Required(ErrorMessage = "Ton (Key) bilgisi zorunludur.")]
    [StringLength(20, ErrorMessage = "Ton bilgisi en fazla 20 karakter olabilir.")]
    [Display(Name = "Ton (Örn: Am, C, Gm)")]
    public string Key { get; set; } = string.Empty;

    [Display(Name = "MusicXML İçeriği")]
    public string? Content { get; set; }

    [Display(Name = "MusicXML Dosyası (.musicxml / .xml)")]
    public IFormFile? MusicXmlFile { get; set; }

    public SelectList? Songs { get; set; }
    public SelectList? Instruments { get; set; }
}