using Microsoft.AspNetCore.Identity;

namespace CleanArchitect.Domain.Entities.Identity
{
    public class EBikeRole : IdentityRole
    {
        public string? Description { get; set; }
    }
}
