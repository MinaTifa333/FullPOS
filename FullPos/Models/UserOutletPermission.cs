using FullPos.Data;

namespace FullPos.Models
{
    public class UserOutletPermission
    {
        public string UserId { get; set; } = null!;
        public int OutletId { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
