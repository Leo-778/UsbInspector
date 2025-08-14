namespace UsbInspector.Models
{
    public class UsbDeviceInfo
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string PNPClass { get; set; }
        public string ClassGuid { get; set; }
        public string Manufacturer { get; set; }
        public string PNPDeviceID { get; set; }
        public string DeviceID { get; set; }
    }
}