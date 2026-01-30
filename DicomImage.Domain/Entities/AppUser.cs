using Microsoft.AspNetCore.Identity;

namespace DicomImage.Domain.Entities
{
    public class AppUser: IdentityUser
    {
        public string Name { get; set; }
    }
}
