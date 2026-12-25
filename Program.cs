namespace GN50_C_OOP02_C_OOP02;

// Shape required by the instructor's recording: one repository per assignment, each numbered
// requirement inside a #region with the requirement text from the sheet above it.
internal class Program
{
    #region Infrastructure - the value object every requirement above depends on
    // DeliveryAddress stays a struct, as Assignment 01 and this sheet require.
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
    
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
    
        public override string ToString() => $"{BuildingNumber} {Street}, {City}";
    }
    #endregion
    static void Main(string[] args)
    {
    }
}
