
using System.ComponentModel.DataAnnotations;

namespace Notera.Web.ViewModels;

public class SongFormViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Şarkı adı zorunludur.")]
    [StringLength(200, ErrorMessage = "Şarkı adı en fazla 200 karakter olabilir.")]
    [Display(Name = "Şarkı Adı")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sanatçı adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Sanatçı adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Sanatçı")]
    public string Artist { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Albüm adı en fazla 200 karakter olabilir.")]
    [Display(Name = "Albüm")]
    public string? Album { get; set; }

    [Url(ErrorMessage = "Geçerli bir bağlantı giriniz.")]
    [StringLength(500, ErrorMessage = "Bağlantı en fazla 500 karakter olabilir.")]
    [Display(Name = "YouTube Bağlantısı")]
    public string? YoutubeUrl { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(YoutubeUrl))
            yield break;

        if (!Uri.TryCreate(YoutubeUrl.Trim(), UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps
            || !(uri.Host.Equals("youtube.com", StringComparison.OrdinalIgnoreCase)
                || uri.Host.Equals("www.youtube.com", StringComparison.OrdinalIgnoreCase)
                || uri.Host.Equals("m.youtube.com", StringComparison.OrdinalIgnoreCase)
                || uri.Host.Equals("youtu.be", StringComparison.OrdinalIgnoreCase)))
        {
            yield return new ValidationResult(
                "Geçerli bir HTTPS YouTube bağlantısı giriniz.",
                new[] { nameof(YoutubeUrl) });
        }
    }
}
