using System.Collections.Generic;

namespace UsbInspector.Models
{
    public class UsbNetworkAdapterInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string TypeHint { get; set; }
        public string PNPDeviceID { get; set; }
        public string Guid { get; set; }
        public string MACAddress { get; set; }
        public bool? NetEnabled { get; set; }
        public string ConnectionStatus { get; set; }
        public bool? DHCPEnabled { get; set; }
        public List<string> IPAddresses { get; set; }
        public List<string> IPv4Addresses { get; set; }
        public List<string> IPv6Addresses { get; set; }
    }
}