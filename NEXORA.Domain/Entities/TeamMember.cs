namespace NEXORA.Domain.Entities;

public class TeamMember
{
    public int Id { get; set; }
    public Guid MemberId{get;set;}
    public int TeamId { get; set; }


    public Team Team{get;set;}
    public Employee Employee { get; set; }
}