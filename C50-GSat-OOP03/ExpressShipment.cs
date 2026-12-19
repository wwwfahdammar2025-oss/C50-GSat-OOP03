namespace C50_GSat_OOP03
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        // ExtraFee: must be greater than or equal to 0.
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        // Part 02 - Question 2 (full question in StandardShipment.cs).
        // Constructor chaining: base(...) initializes all the inherited members.
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        // Part 02 - Question 3 (full question in StandardShipment.cs).
        // DeliveryFee + (Weight x 5) + ExtraFee
        // base.EstimatedCost already calculates DeliveryFee + (Weight x 5).
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        public override string ShipmentType
        {
            get { return "Express Shipment"; }
        }

        // Part 02 - Question 4 (full question in StandardShipment.cs).
        // Base fields, then Extra Fee, then Estimated Cost.
        public override void PrintShipment()
        {
            PrintBaseInfo();
            PrintLine("Extra Fee", $"{ExtraFee} EGP");
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }
    }
}
