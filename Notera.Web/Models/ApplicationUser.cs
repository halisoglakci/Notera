using Microsoft.AspNetCore.Identity;

namespace Notera.Web.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}