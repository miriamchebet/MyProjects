namespace EMS.Models.Estate.ViewModels
{
    public class UnitSearchViewModel
    {
        public int HouseUnitId { get; set; }
        public string UnitNumber { get; set; }
        public string Block { get; set; }
        public string? PrincipalResidentName { get; set; }
        public string? NationalId { get; set; }
        public int? PrincipalResidentId { get; set; }
        public List<string>? OtherResidents { get; set; }
    }
}
