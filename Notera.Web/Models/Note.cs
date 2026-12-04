namespace Notera.Web.Models;

public class Note
{
    public int Id { get; set; }

    public int SongId { get; set; }
    public Song? Song { get; set; }

    public int InstrumentId { get; set; }
    public Instrument? Instrument { get; set; }

    // MusicXML formatındaki nota içeriği
    public string Content { get; set; } = string.Empty;

    // Şarkının tonu (Örn: Am, C)
    public string Key { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}