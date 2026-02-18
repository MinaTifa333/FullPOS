namespace FullPos.Models
{
    public class UserCategoryPermission
    {
        public string UserId { get; set; } = null!;
        public int CategoryId { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

}
