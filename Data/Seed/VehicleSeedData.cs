namespace EMS.Data.Seed
{
    public static class VehicleSeedData
    {
        public static readonly List<string> VehicleMakes = new()
        {
            "Toyota", "Nissan", "Honda", "Mazda", "Mitsubishi",
            "Ford", "Volkswagen", "BMW", "Mercedes-Benz", "Subaru",
            "Hyundai", "Kia", "Peugeot", "Isuzu", "Suzuki"
        };

        public static readonly Dictionary<string, List<string>> VehicleModels = new()
        {
            ["Toyota"] = new() { "Corolla", "Premio", "Noah", "Probox", "Vitz", "RAV4", "Hilux", "Land Cruiser" },
            ["Nissan"] = new() { "X-Trail", "Note", "Sylphy", "Ad Van", "March" },
            ["Honda"] = new() { "Fit", "CR-V", "Stream", "Insight" },
            ["Mazda"] = new() { "Demio", "Axela", "CX-5", "Atenza" },
            ["Subaru"] = new() { "Forester", "Impreza", "Outback", "Legacy" }
        };

        public static readonly List<string> VehicleColors = new()
        {
            "White", "Black", "Silver", "Gray", "Blue",
            "Red", "Green", "Maroon", "Gold", "Yellow"
        };
    }
}
