namespace C50_GSat_OOP03
{
    // ==================== Part 02 - Question 8 ====================
    // 8 Sealed Class
    // Create CompletedShipment, inheriting from Shipment, and mark the class sealed.

    // Solution:
    // "sealed" means no other class can inherit from CompletedShipment.
    // A completed shipment is a final state, so it does not need child classes.
    // The class itself can still inherit from Shipment.
    public sealed class CompletedShipment : Shipment
    {
        // Constructor chaining: base(...) initializes all the inherited members.
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType
        {
            get { return "Completed Shipment"; }
        }

        // A completed shipment has no additional fields, so the base version prints everything it needs.
        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }
}
