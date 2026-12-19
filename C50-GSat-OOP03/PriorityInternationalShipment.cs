namespace C50_GSat_OOP03
{
    // Part 02 - Question 9 (full question in InternationalShipment.cs).
    // PriorityInternationalShipment is an InternationalShipment with priority customs handling.
    // The class is NOT sealed: it can still have child classes.
    public class PriorityInternationalShipment : InternationalShipment
    {
        // Constructor chaining: base(...) initializes all the inherited members.
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public override string ShipmentType
        {
            get { return "Priority International Shipment"; }
        }

        // Sealed method: "sealed override" means this is the FINAL version of the method.
        // A child class of PriorityInternationalShipment cannot override it again.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report");
            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Destination Country", DestinationCountry);
            PrintLine("Customs Fee", $"{CustomsFee} EGP");
            PrintLine("Handling", "Priority clearance");
        }
    }
}
