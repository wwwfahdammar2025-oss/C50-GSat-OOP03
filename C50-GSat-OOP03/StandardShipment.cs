namespace C50_GSat_OOP03
{
    // ==================== Part 02 - Question 2 ====================
    // 2 Constructor Chaining
    // Every derived class calls the base Shipment constructor with base(...) instead of repeating its initialization code.
    //   Derived Class         | Must chain to
    //   StandardShipment      | base(...) -> Shipment
    //   ExpressShipment       | base(...) -> Shipment
    //   InternationalShipment | base(...) -> Shipment

    // Solution:
    // Each derived class constructor ends with ": base(...)", so the shared fields are
    // initialized once, inside the Shipment constructor. See the constructors below and in
    // ExpressShipment.cs and InternationalShipment.cs.

    // StandardShipment has no extra properties.
    // It uses the cost formula of Shipment: DeliveryFee + (Weight x 5).
    public class StandardShipment : Shipment
    {
        // Constructor chaining: base(...) initializes all the inherited members.
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType
        {
            get { return "Standard Shipment"; }
        }
    }
}
