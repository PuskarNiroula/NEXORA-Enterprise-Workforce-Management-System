using NEXORA.Domain.Enums;

namespace NEXORA.Domain.Entities;

public class Team
{
    public int TeamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public TeamStatusEnum Status { get; set; }
    public string? TeamLead { get; set; }

    public Department Department { get; set; } = null!;
    public Employee? TeamLeadEmployee { get; set; }
}