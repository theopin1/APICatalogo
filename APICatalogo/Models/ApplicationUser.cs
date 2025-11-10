using Microsoft.AspNetCore.Identity;

namespace APICatalogo.Models
{
    public class ApplicationUser : IdentityUser
    {
        public String? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
    }
}
