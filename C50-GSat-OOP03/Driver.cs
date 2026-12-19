namespace C50_GSat_OOP03
{
    // ==================== Part 02 - Question 5 ====================
    // 5 Class Relationships
    // Aggregation - create a Driver class (DriverId, FullName, PhoneNumber), then add a Driver property to DeliveryCenter. The driver must be able to exist independently of the delivery center.
    // Composition - every Shipment owns exactly one DeliveryAddress. It cannot outlive its shipment.

    // Solution:
    // Aggregation (DeliveryCenter "has a" Driver): the Driver is created OUTSIDE the delivery center
    // and only assigned to its Driver property. The driver still exists if the center is removed
    // or if the property is set to null, and the same driver can even be assigned to another center.
    // Composition (Shipment "owns" a DeliveryAddress): see Shipment.Destination.
    public class Driver
    {
        // Private fields start with valid values, so a driver is always valid.
        private int _driverId;
        private string _fullName = "Unknown";
        private string _phoneNumber = "Unknown";

        // DriverId: read-only from outside the class. It must be greater than 0.
        // The default value 0 means "no valid id was given".
        public int DriverId
        {
            get { return _driverId; }
            private set
            {
                if (value > 0)
                    _driverId = value;
            }
        }

        // FullName: cannot be null, empty, or whitespace.
        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _fullName = value;
            }
        }

        // PhoneNumber: cannot be null, empty, or whitespace.
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _phoneNumber = value;
            }
        }

        // The properties reject invalid values, so the default values stay.
        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
