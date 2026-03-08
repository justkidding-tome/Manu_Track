namespace Manu_Track.Models
{
    public static class ComponentCategories
    {
        public const string CPU = "CPU";
        public const string GPU = "GPU";
        public const string Motherboard = "Motherboard";
        public const string RAM = "RAM";
        public const string Storage = "Storage";
        public const string PowerSupply = "Power Supply";
        public const string Case = "PC Case";
        public const string Cooling = "Cooling";
        public const string Peripheral = "Peripheral";
        public const string Cable = "Cables & Accessories";
        public const string Other = "Other";

        public static List<string> GetAll()
        {
            return new List<string>
            {
                CPU, GPU, Motherboard, RAM, Storage,
                PowerSupply, Case, Cooling, Peripheral, Cable, Other
            };
        }

        public static Dictionary<string, string> GetCategoriesWithIcons()
        {
            return new Dictionary<string, string>
            {
                { CPU, "fa-microchip" },
                { GPU, "fa-display" },
                { Motherboard, "fa-memory" },
                { RAM, "fa-sd-card" },
                { Storage, "fa-hard-drive" },
                { PowerSupply, "fa-plug" },
                { Case, "fa-computer" },
                { Cooling, "fa-fan" },
                { Peripheral, "fa-keyboard" },
                { Cable, "fa-ethernet" },
                { Other, "fa-box" }
            };
        }
    }
}
