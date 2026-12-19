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

        // ==================== Part 02 - Question 3 ====================
        // 3 Override EstimatedCost
        //   Class                 | Formula
        //   StandardShipment      | uses the inherited calculation, unmodified
        //   ExpressShipment       | DeliveryFee + (Weight x 5) + ExtraFee
        //   InternationalShipment | DeliveryFee + (Weight x 5) + CustomsFee

        // Solution:
        // StandardShipment does NOT override EstimatedCost, so it uses the inherited
        // calculation from Shipment: DeliveryFee + (Weight x 5).

        public override string ShipmentType
        {
            get { return "Standard Shipment"; }
        }

        // ==================== Part 02 - Question 4 ====================
        // 4 Override PrintShipment()
        // Every derived class overrides PrintShipment(). Base fields are inherited; each row below is additional to the base set.
        //   Field                                          | Standard | Express | International
        //   Tracking / Description / Weight / Delivery Fee | yes      | yes     | yes
        //   Estimated Cost                                 | yes      | yes     | yes
        //   Extra Fee                                      | -        | yes     | -
        //   Destination Country                            | -        | -       | yes
        //   Customs Fee                                    | -        | -       | yes

        // Solution:
        // StandardShipment has no additional fields, so the base version prints everything it needs.
        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }
}
