using FullPos.Models;
using Microsoft.AspNetCore.Identity;

namespace FullPos.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public UserProfile? Profile { get; set; }
        public ICollection<UserOutlet> UserOutlets { get; set; } = new List<UserOutlet>();

        public string Adress { get; set; } = string.Empty;

        public int? LastSeenOnlineOrderId { get; set; }

        public DateTime LastSeenDueCheckAlert { get; set; } = DateTime.MinValue;
        
        public DateTime LastSeenDueCheckTime { get; set; } = DateTime.MinValue;
    }

}
