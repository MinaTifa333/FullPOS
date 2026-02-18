using FullPos.Data;

namespace FullPos.Models
{
    public class UserOutlet
    {
        public string UserId { get; set; } = null!;
        public ApplicationUser? User { get; set; }

        public int OutletId { get; set; }
        public Outlet? Outlet { get; set; }
    }

}
