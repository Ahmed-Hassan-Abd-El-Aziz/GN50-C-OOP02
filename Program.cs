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

    #region Requirement 2
    // 2. Create Three Shipment Types StandardShipment Create a class named StandardShipment that
    // inherits from Shipment. This class does not contain any additional properties. Create a
    // constructor that initializes all inherited members using constructor chaining.
    // ExpressShipment Create a class named ExpressShipment that inherits from Shipment. Add the
    // following property: Property Type ExtraFee decimal Requirements: ExtraFee must be greater
    // than or equal to 0. Override the EstimatedCost property to include the extra fee. Formula:
    // DeliveryFee + (Weight × 5) + ExtraFee Create a constructor that initializes all inherited
    // members and ExtraFee. InternationalShipment Create a class named InternationalShipment that
    // inherits from Shipment. Add the following properties: Property Type DestinationCountry string
    // CustomsFee decimal Requirements: DestinationCountry cannot be null, empty, or whitespace.
    // CustomsFee must be greater than or equal to 0. Override the EstimatedCost property to include
    // the customs fee. Formula: DeliveryFee + (Weight × 5) + CustomsFee Create a constructor that
    // initializes all inherited members and the new properties.
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;
    
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
    
        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }
    
        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;
    }

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry = string.Empty;
        private decimal _customsFee;
    
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
    
        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be empty.");
                _destinationCountry = value;
            }
        }
    
        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                _customsFee = value;
            }
        }
    
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;
    }

    #endregion

    #region Requirement 3
    // 3. DeliveryCenter Class Extend your DeliveryCenter class. The class should contain: Member
    // Type CenterName string Shipments Shipment[] Requirements: The center can store up to 20
    // shipments. The Shipment array must be private. Keep the indexers from Assignment 01. Keep the
    // AddShipment() method from Assignment 01. Add the following methods: RemoveShipment Searches
    // for a shipment using its tracking code. If found: Remove the shipment. Return true.
    // Otherwise: Return false. PrintAllShipments void PrintAllShipments() Print all stored
    // shipments.
    public class DeliveryCenter
    {
        private const int Capacity = 20;
        private readonly Shipment[] _shipments = new Shipment[Capacity];
        private int _count;
    
        public DeliveryCenter(string centerName) => CenterName = centerName;
    
        public string CenterName { get; set; }
    
        public int Count => _count;
    
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException($"No shipment at index {index}.");
                return _shipments[index];
            }
        }
    
        public Shipment this[string trackingCode]
        {
            get
            {
                int index = IndexOf(trackingCode);
                if (index < 0)
                    throw new KeyNotFoundException($"No shipment with tracking code {trackingCode}.");
                return _shipments[index];
            }
        }
    
        public bool AddShipment(Shipment shipment)
        {
            if (_count >= Capacity)
                return false;
            _shipments[_count++] = shipment;
            return true;
        }
    
        public bool RemoveShipment(string trackingCode)
        {
            int index = IndexOf(trackingCode);
            if (index < 0)
                return false;
            for (int i = index; i < _count - 1; i++)
                _shipments[i] = _shipments[i + 1];
            _shipments[--_count] = null!;
            return true;
        }
    
        public void PrintAllShipments()
        {
            Console.WriteLine($"Center: {CenterName} ({_count} shipment(s))");
            for (int i = 0; i < _count; i++)
                _shipments[i].PrintShipment();
        }
    
        private int IndexOf(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
                if (_shipments[i].TrackingCode == trackingCode)
                    return i;
            return -1;
        }
    }
    #endregion

    #region Requirement 4
    // 4. Demonstrate Class Relationships Your project must demonstrate the following relationships.
    // Inheritance Shipment ├── StandardShipment ├── ExpressShipment └── InternationalShipment
    // The hierarchy above is the demonstration: Shipment is the parent, the three
    // shipment types inherit from it, and DeliveryCenter holds Shipment references.
    // Main below stores all three kinds in one Shipment[] to prove the relationship.
    #endregion

    static void Main(string[] args)
    {
        #region Requirement 5
        // 5. In Main Build a Console Application that performs the following: Create a
        // DeliveryCenter. Read the center name from the user. Create one StandardShipment. Create
        // one ExpressShipment. Create one InternationalShipment. Read all shipment data from the
        // user. Add the shipments to the delivery center. Print all shipments. Search for a
        // shipment using the existing tracking code indexer. Remove one shipment using its tracking
        // code. Print the remaining shipments. Expected Output (Example)
        {
                var center = new DeliveryCenter("Alexandria Center");
        
                center.AddShipment(new StandardShipment("TRK-001", "Books", 2.5m, 30m, new DeliveryAddress("Alexandria", "Corniche", 12)));
                center.AddShipment(new ExpressShipment("TRK-002", "Laptop", 1.2m, 45m, new DeliveryAddress("Cairo", "Nasr City", 8), 25m));
                center.AddShipment(new InternationalShipment("TRK-003", "Spare parts", 4m, 60m, new DeliveryAddress("Dubai", "Sheikh Zayed Rd", 5), "UAE", 120m));
        
                Console.WriteLine("All shipments:");
                center.PrintAllShipments();
        
                Console.WriteLine("\nLookup by tracking code indexer:");
                center["TRK-002"].PrintShipment();
        
                Console.WriteLine("\nRemoving TRK-002...");
                Console.WriteLine(center.RemoveShipment("TRK-002") ? "Removed." : "Not found.");
                Console.WriteLine("\nRemaining shipments:");
                center.PrintAllShipments();
            
        }
        #endregion


    }
}
