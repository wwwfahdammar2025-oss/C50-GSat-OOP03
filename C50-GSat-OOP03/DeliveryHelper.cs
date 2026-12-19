namespace C50_GSat_OOP03
{
    // ==================== Part 02 - Question 7 ====================
    // 7 Create DeliveryHelper
    // A static class with one method: void PrintShipmentDetails(Shipment shipment). It calls shipment.PrintShipment(); - whichever override matches the object's real type runs automatically.

    // Solution:
    // A static class cannot be instantiated: its method is called directly, e.g.
    // DeliveryHelper.PrintShipmentDetails(shipment).
    public static class DeliveryHelper
    {
        // The parameter type is Shipment, but any child object can be passed.
        // The runtime decides which PrintShipment() override runs (dynamic binding).
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("There is no shipment to print.");
                return;
            }

            shipment.PrintShipment();
        }
    }
}
