using System.ComponentModel.DataAnnotations;

public class ResidentViewModel
{
    public int Id { get; set; }

    public string FullName { get; set; }

    public string Phone { get; set; }

    public string Relationship { get; set; }

    public int HouseUnitId { get; set; }

    // Only used when creating a principal
    [EmailAddress]
    public string? PrincipalEmail { get; set; }
}
