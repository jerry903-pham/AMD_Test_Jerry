using Microsoft.AspNetCore.Identity;

namespace CleanArchitect.Domain.Entities.Identity
{
    public class EBikeUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? DisplayName { get; set; }
        public string? Avatar { get; set; }
    }
}
