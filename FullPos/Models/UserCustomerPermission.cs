
namespace FullPos.Models
{
    public class UserCustomerPermission
    {
        public string UserId { get; set; } = null!;
        public int CustomerId { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
