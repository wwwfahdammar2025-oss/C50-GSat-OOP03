namespace C50_GSat_OOP03
{
    // ==================== Part 02 - Question 1 ====================
    // 1 Update the Shipment Class
    // Keep every member from Assignment 02, then make two members polymorphic:
    //   Member          | Change
    //   EstimatedCost   | Convert to a virtual property so each derived class can calculate its own cost.
    //   PrintShipment() | Convert to a virtual method. Every child class will override it.
    // Method Overloading - add two versions of the weight-update method:
    //   # | Behavior
    //   1 | Updates the shipment weight.
    //   2 | Updates the shipment weight after adding the extra packing weight.

    // Solution:
    // Every member of Assignment 02 is kept. EstimatedCost and PrintShipment() are virtual,
    // and UpdateWeight() has two overloads (see the comments next to each member).

    // Shipment is now a class (reference type) and the parent of all shipment types.
    // All the validation rules of Assignment 01 are kept.
    public class Shipment
    {
        // Private fields start with valid values, so a shipment is always valid.
        private string _trackingCode = "UNKNOWN";
        private string _description = "Unknown";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50;

        // TrackingCode: read-only from outside the class (private setter).
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        // Description: read/write property. Cannot be null, empty, or whitespace.
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Weight: read/write property. Must be greater than 0.
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // DeliveryFee: public getter and private setter. Must be greater than 0.
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Destination: public read/write property.
        // Composition (Part 02 - Question 5): every shipment owns exactly one DeliveryAddress.
        // DeliveryAddress is a struct, so the shipment keeps its own copy inside itself.
        // It can never be null, it is not shared with other shipments, and it cannot outlive the shipment.
        public DeliveryAddress Destination { get; set; }

        // EstimatedCost: calculated when requested (no field).
        // It is virtual so that the child classes can override it.
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // ShipmentType: the title printed above each shipment. Child classes override it.
        public virtual string ShipmentType
        {
            get { return "Shipment"; }
        }

        // First constructor: receives only trackingCode and uses default values.
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Second constructor: receives all the values.
        // The properties reject invalid values, so the default values stay.
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            Destination = destination;
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        // Updates the fee only when newFee is greater than 0.
        public void UpdateDeliveryFee(decimal newFee)
        {
            // The DeliveryFee setter already ignores values that are not greater than 0.
            DeliveryFee = newFee;
        }

        // Overload 1: updates the shipment weight.
        // The Weight setter already ignores values that are not greater than 0.
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        // Overload 2: updates the shipment weight after adding the extra packing weight.
        // Nothing changes if the new weight is not greater than 0 or the packing weight is negative.
        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight <= 0 || packingWeight < 0)
                return;

            Weight = newWeight + packingWeight;
        }

        // Prints all shipment information, including the estimated cost.
        // It is virtual so that the child classes can override it.
        public virtual void PrintShipment()
        {
            PrintBaseInfo();
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        // Prints the title and the fields that every shipment has.
        // It is protected, so only this class and its child classes can use it.
        // Destination is not printed because the field list of Part 02 - Question 4 does not include it.
        protected void PrintBaseInfo()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();

            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Description", Description);
            PrintLine("Weight", $"{Weight} KG");
            PrintLine("Delivery Fee", $"{DeliveryFee} EGP");
        }

        // Prints one line as "Label : Value" with aligned labels.
        protected static void PrintLine(string label, object value)
        {
            Console.WriteLine($"{label.PadRight(20)}: {value}");
        }
    }
}
