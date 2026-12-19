namespace C50_GSat_OOP03
{
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        // DestinationCountry: cannot be null, empty, or whitespace.
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        // CustomsFee: must be greater than or equal to 0.
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        // Part 02 - Question 2 (full question in StandardShipment.cs).
        // Constructor chaining: base(...) initializes all the inherited members.
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // Part 02 - Question 3 (full question in StandardShipment.cs).
        // DeliveryFee + (Weight x 5) + CustomsFee
        // base.EstimatedCost already calculates DeliveryFee + (Weight x 5).
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        public override string ShipmentType
        {
            get { return "International Shipment"; }
        }

        // Part 02 - Question 4 (full question in StandardShipment.cs).
        // Base fields, then Destination Country and Customs Fee, then Estimated Cost.
        public override void PrintShipment()
        {
            PrintBaseInfo();
            PrintLine("Destination Country", DestinationCountry);
            PrintLine("Customs Fee", $"{CustomsFee} EGP");
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        // ==================== Part 02 - Question 9 ====================
        // 9 Sealed Method
        // In InternationalShipment, add a virtual GenerateCustomsReport(). In PriorityInternationalShipment (inherits from InternationalShipment), override it and mark that override sealed.

        // Solution:
        // Step 1 (this class): GenerateCustomsReport() is virtual, so child classes can override it.
        // Step 2 (PriorityInternationalShipment.cs): the override is marked sealed.
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Destination Country", DestinationCountry);
            PrintLine("Customs Fee", $"{CustomsFee} EGP");
        }
    }
}
