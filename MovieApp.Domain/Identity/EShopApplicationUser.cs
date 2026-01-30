using Microsoft.AspNetCore.Identity;

namespace MovieApp.Domain.Identity
{
    public class MovieAppApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
    }
}
