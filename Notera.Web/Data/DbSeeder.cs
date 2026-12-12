using Microsoft.EntityFrameworkCore;
using Notera.Web.Models;

using Microsoft.AspNetCore.Identity;

using Microsoft.Extensions.Configuration;

namespace Notera.Web.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // 1. Başlangıç enstrümanları
        var instruments = new List<Instrument>
        {
            new Instrument
            {
                Name = "Gitar",
                Description = "Telli müzik aleti.",
                ImageUrl = "/images/instruments/guitar.png"
            },
            new Instrument
            {
                Name = "Piyano",
                Description = "Tuşlu müzik aleti.",
                ImageUrl = "/images/instruments/piano.png"
            },
            new Instrument
            {
                Name = "Bağlama",
                Description = "Geleneksel Türk telli müzik aleti.",
                ImageUrl = "/images/instruments/baglama.png"
            }
        };

        foreach (var instrument in instruments)
        {
            var exists = await context.Instruments
                .AnyAsync(i => i.Name == instrument.Name);

            if (!exists)
            {
                context.Instruments.Add(instrument);
            }
        }

        await context.SaveChangesAsync();

        // 2. Başlangıç şarkıları
        var songs = new List<Song>
        {
            new Song
            {
                Title = "Gülpembe",
                Artist = "Barış Manço"
            },
            new Song
            {
                Title = "Aynalı Kemer",
                Artist = "Barış Manço"
            },
            new Song
            {
                Title = "Sarı Çizmeli Mehmet Ağa",
                Artist = "Barış Manço"
            },
            new Song
            {
                Title = "MusicXML Test",
                Artist = "Notera"
            }
        };

        foreach (var song in songs)
        {
            var exists = await context.Songs.AnyAsync(s =>
                s.Title == song.Title &&
                s.Artist == song.Artist);

            if (!exists)
            {
                context.Songs.Add(song);
            }
        }

        await context.SaveChangesAsync();

        // 3. Test şarkısının bulunması
        var testSong = await context.Songs.FirstAsync(s =>
            s.Title == "MusicXML Test" &&
            s.Artist == "Notera");

        // 4. Enstrümanlara örnek nota eklenmesi
        foreach (var instrument in instruments)
        {
            var dbInstrument = await context.Instruments
                .FirstAsync(i => i.Name == instrument.Name);

            var exists = await context.Notes.AnyAsync(n =>
                n.SongId == testSong.Id &&
                n.InstrumentId == dbInstrument.Id);

            if (!exists)
            {
                context.Notes.Add(new Note
                {
                    SongId = testSong.Id,
                    InstrumentId = dbInstrument.Id,
                    Key = "C",
                    Content = CreateSampleMusicXml(instrument.Name)
                });
            }
        }

        await context.SaveChangesAsync();
    }

    // Başlangıç kullanıcı rollerinin oluşturulması
    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        var roles = new[] { "Admin", "User" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"'{role}' rolü oluşturulamadı: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    public static async Task SeedAdminAsync(
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration)
    {
        var userName = configuration["Admin:UserName"];
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser != null)
        {
            if (await userManager.IsInRoleAsync(existingUser, "Admin"))
                return;

            throw new InvalidOperationException(
                "Admin e-posta adresi başka bir kullanıcıya ait.");
        }

        var admin = new ApplicationUser
        {
            UserName = userName,
            Email = email
        };

        var result = await userManager.CreateAsync(admin, password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }

        var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

        if (!roleResult.Succeeded)
        {
            var deleteResult = await userManager.DeleteAsync(admin);

            if (!deleteResult.Succeeded)
                throw new InvalidOperationException(
                    "Başarısız Admin kaydı geri alınamadı.");

            throw new InvalidOperationException(
                "Admin rolü atanamadı.");
        }
    }

    private static string CreateSampleMusicXml(string instrumentName)
    {
        return $"""
            <?xml version="1.0" encoding="UTF-8"?>
            <score-partwise version="4.0">
              <part-list>
                <score-part id="P1">
                  <part-name>{instrumentName}</part-name>
                </score-part>
              </part-list>
              <part id="P1">
                <measure number="1">
                  <attributes>
                    <divisions>1</divisions>
                    <key>
                      <fifths>0</fifths>
                    </key>
                    <time>
                      <beats>4</beats>
                      <beat-type>4</beat-type>
                    </time>
                    <clef>
                      <sign>G</sign>
                      <line>2</line>
                    </clef>
                  </attributes>
                  <note>
                    <pitch><step>C</step><octave>4</octave></pitch>
                    <duration>1</duration>
                    <type>quarter</type>
                  </note>
                  <note>
                    <pitch><step>D</step><octave>4</octave></pitch>
                    <duration>1</duration>
                    <type>quarter</type>
                  </note>
                  <note>
                    <pitch><step>E</step><octave>4</octave></pitch>
                    <duration>1</duration>
                    <type>quarter</type>
                  </note>
                  <note>
                    <pitch><step>F</step><octave>4</octave></pitch>
                    <duration>1</duration>
                    <type>quarter</type>
                  </note>
                </measure>
              </part>
            </score-partwise>
            """;
    }
}