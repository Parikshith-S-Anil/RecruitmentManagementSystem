namespace RecruitmentManagementSystem.Models
{
    public class RolePermission
    {
        public int Id { get; set; }
        public string RoleId { get; set; }
        public string PermissionName { get; set; }
        public string? Module { get; set; }
        public bool IsGranted { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
