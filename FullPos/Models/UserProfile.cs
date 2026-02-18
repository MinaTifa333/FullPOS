using FullPos.Data;

namespace FullPos.Models
{
    public class UserProfile
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string UserId { get; set; } = null!; // FK to Identity
        public ApplicationUser? User { get; set; }

        public int? OutletId { get; set; }
        public Outlet? Outlet { get; set; }
    }

}
