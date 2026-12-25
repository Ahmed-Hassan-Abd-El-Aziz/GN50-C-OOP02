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

    #region Requirement 1
    // 1. Shipment Class Reuse your Shipment class from Assignment 01. The class should still
    // contain the following properties: Property Type TrackingCode string Description string Weight
    // decimal DeliveryFee decimal Destination DeliveryAddress Keep all validation rules from
    // Assignment 01. The class should also keep: Constructor Overloading EstimatedCost property
    // UpdateDeliveryFee() PrintShipment()
    public class Shipment
    {
        private string _trackingCode = string.Empty;
        private decimal _weight;
        private decimal _deliveryFee;
    
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
    
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
            : this(trackingCode, description, weight, deliveryFee, default)
        {
        }
    
        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }
    
        public string Description { get; set; } = string.Empty;
    
        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                _weight = value;
            }
        }
    
        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }
    
        public DeliveryAddress Destination { get; set; }
    
        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);
    
        public void UpdateDeliveryFee(decimal newFee) => DeliveryFee = newFee;
    
        public virtual void PrintShipment()
        {
            Console.WriteLine($"  [{GetType().Name}] {TrackingCode} | {Description} | {Weight} kg | cost {EstimatedCost:N2} | {Destination}");
        }
    }
    #endregion


    }
}
