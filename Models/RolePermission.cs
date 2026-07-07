namespace RecruitmentManagementSystem.Models
{
    public class RolePermission
    {
        public int Id { get; set; }
        public string RoleId { get; set; } = string.Empty;
        public string PermissionName { get; set; } = string.Empty;
        public string? Module { get; set; }
        public bool IsGranted { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
