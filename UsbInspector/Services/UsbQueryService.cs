using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using UsbInspector.Models;
using UsbInspector.Utils;

namespace UsbInspector.Services
{
    public class UsbQueryService
    {
        public Task<List<UsbNetworkAdapterInfo>> GetUsbNetworkAdaptersAsync(bool onlyConnected = false, bool onlyHasIp = false)
            => Task.Run(() => GetUsbNetworkAdapters(onlyConnected, onlyHasIp));

        public Task<List<UsbDeviceInfo>> GetUsbNonNetworkUsbDevicesAsync()
            => Task.Run(GetUsbNonNetworkUsbDevices);

        public List<UsbNetworkAdapterInfo> GetUsbNetworkAdapters(bool onlyConnected = false, bool onlyHasIp = false)
        {
            var list = new List<UsbNetworkAdapterInfo>();
            var qAdapters = new SelectQuery("SELECT * FROM Win32_NetworkAdapter WHERE PNPDeviceID LIKE 'USB%' AND PhysicalAdapter = True");
            using (var searcher = new ManagementObjectSearcher(qAdapters))
            {
                foreach (ManagementObject mo in searcher.Get())
                {
                    try
                    {
                        var index = (uint)(mo["Index"] ?? 0u);
                        var guid = Convert.ToString(mo["GUID"] ?? string.Empty);
                        var pnpId = Convert.ToString(mo["PNPDeviceID"] ?? string.Empty);
                        var name = Convert.ToString(mo["Name"] ?? string.Empty);
                        var desc = Convert.ToString(mo["Description"] ?? string.Empty);
                        var netEnabled = mo["NetEnabled"] as bool?;
                        var mac = Convert.ToString(mo["MACAddress"] ?? string.Empty);
                        var connStatus = Convert.ToString(mo["NetConnectionStatus"] ?? "");

                        var cfg = GetAdapterConfigByIndex(index);
                        var allIp = cfg?["IPAddress"] is string[] ips ? ips.ToList() : new List<string>();
                        var ipv4 = allIp.Where(s => s != null && s.Contains(".")).ToList();
                        var ipv6 = allIp.Where(s => s != null && s.Contains(":")).ToList();
                        var dhcp = cfg?["DHCPEnabled"] as bool?;

                        var isConnected = connStatus == "2" || (netEnabled ?? false);
                        if (onlyConnected && !isConnected) continue;
                        if (onlyHasIp && (ipv4.Count == 0 && ipv6.Count == 0)) continue;

                        var typeHint = GuessType(desc, name);

                        list.Add(new UsbNetworkAdapterInfo
                        {
                            Name = name,
                            Description = desc,
                            TypeHint = typeHint,
                            PNPDeviceID = pnpId,
                            Guid = guid,
                            MACAddress = string.IsNullOrWhiteSpace(mac) ? (cfg?["MACAddress"] as string ?? "") : mac,
                            NetEnabled = netEnabled,
                            ConnectionStatus = MapConnectionStatus(connStatus),
                            DHCPEnabled = dhcp,
                            IPAddresses = allIp,
                            IPv4Addresses = ipv4,
                            IPv6Addresses = ipv6
                        });
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn("Failed reading a network adapter: " + ex.Message);
                    }
                }
            }
            return list.OrderBy(x => x.Name).ToList();
        }

        public List<UsbDeviceInfo> GetUsbNonNetworkUsbDevices()
        {
            var netPnps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var qAdapters = new SelectQuery("SELECT PNPDeviceID FROM Win32_NetworkAdapter WHERE PNPDeviceID LIKE 'USB%'");
            using (var s = new ManagementObjectSearcher(qAdapters))
            {
                foreach (ManagementObject mo in s.Get())
                {
                    var id = Convert.ToString(mo["PNPDeviceID"] ?? string.Empty);
                    if (!string.IsNullOrWhiteSpace(id)) netPnps.Add(id);
                }
            }

            var list = new List<UsbDeviceInfo>();
            var qPnP = new SelectQuery("SELECT * FROM Win32_PnPEntity WHERE PNPDeviceID LIKE 'USB%'");
            using (var searcher = new ManagementObjectSearcher(qPnP))
            {
                foreach (ManagementObject mo in searcher.Get())
                {
                    var pnpId = Convert.ToString(mo["PNPDeviceID"] ?? string.Empty);
                    if (netPnps.Contains(pnpId)) continue;

                    list.Add(new UsbDeviceInfo
                    {
                        Name = Convert.ToString(mo["Name"] ?? string.Empty),
                        Status = Convert.ToString(mo["Status"] ?? string.Empty),
                        PNPClass = Convert.ToString(mo["PNPClass"] ?? string.Empty),
                        ClassGuid = Convert.ToString(mo["ClassGuid"] ?? string.Empty),
                        Manufacturer = Convert.ToString(mo["Manufacturer"] ?? string.Empty),
                        PNPDeviceID = pnpId,
                        DeviceID = Convert.ToString(mo["DeviceID"] ?? string.Empty),
                    });
                }
            }
            return list.OrderBy(x => x.Name).ToList();
        }

        public List<TopologyNode> BuildUsbNetworkTopology()
        {
            var nodes = new List<TopologyNode>();
            string assocQuery = "ASSOCIATORS OF {Win32_USBController.DeviceID=\"$ID\"} WHERE AssocClass=Win32_USBControllerDevice";

            using (var ctrlSearcher = new ManagementObjectSearcher(new SelectQuery("SELECT * FROM Win32_USBController")))
            {
                foreach (ManagementObject ctrl in ctrlSearcher.Get())
                {
                    var controllerId = Convert.ToString(ctrl["DeviceID"] ?? string.Empty);
                    var controllerName = Convert.ToString(ctrl["Name"] ?? string.Empty);

                    var q = assocQuery.Replace("$ID", EscapeWmiKey(controllerId));
                    using (var assoc = new ManagementObjectSearcher(q))
                    {
                        var top = new TopologyNode { Text = "Controller: " + controllerName, Kind = "Controller" };
                        bool hasChild = false;
                        foreach (ManagementObject dep in assoc.Get())
                        {
                            var pnpId = Convert.ToString(dep["PNPDeviceID"] ?? string.Empty);
                            if (string.IsNullOrEmpty(pnpId)) continue;
                            hasChild = true;

                            var pnpNode = new TopologyNode { Text = "Device: " + (Convert.ToString(dep["Name"]) ?? pnpId), Kind = "PnP" };
                            top.Children.Add(pnpNode);

                            using (var adpSearcher = new ManagementObjectSearcher(new SelectQuery($"SELECT * FROM Win32_NetworkAdapter WHERE PNPDeviceID = \"{EscapeWmiKey(pnpId)}\"")))
                            {
                                foreach (ManagementObject adp in adpSearcher.Get())
                                {
                                    var idx = (uint)(adp["Index"] ?? 0u);
                                    var name = Convert.ToString(adp["Name"] ?? "");
                                    pnpNode.Children.Add(new TopologyNode { Text = "NetAdapter: " + name, Kind = "NetAdapter" });

                                    var cfg = GetAdapterConfigByIndex(idx);
                                    if (cfg != null)
                                    {
                                        var ips = cfg["IPAddress"] as string[] ?? new string[0];
                                        foreach (var ip in ips)
                                            pnpNode.Children.Add(new TopologyNode { Text = "IP: " + ip, Kind = "IP" });
                                    }
                                }
                            }
                        }
                        if (hasChild) nodes.Add(top);
                    }
                }
            }
            return nodes;
        }

        private static string EscapeWmiKey(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string GuessType(string desc, string name)
        {
            var text = ((name ?? "") + " " + (desc ?? "")).ToLowerInvariant();
            if (text.Contains("rndis")) return "RNDIS";
            if (text.Contains("mbim") || text.Contains("mobile broadband")) return "MBIM";
            if (text.Contains("cdc") || text.Contains("ncm") || text.Contains("ecm") || text.Contains("ethernet")) return "CDC";
            return "Unknown";
        }

        private static string MapConnectionStatus(string statusCode)
        {
            switch (statusCode)
            {
                case "0": return "Disconnected";
                case "1": return "Connecting";
                case "2": return "Connected";
                default: return statusCode ?? "";
            }
        }

        private static ManagementObject GetAdapterConfigByIndex(uint index)
        {
            var q = new SelectQuery($"SELECT * FROM Win32_NetworkAdapterConfiguration WHERE Index = {index}");
            using (var s = new ManagementObjectSearcher(q))
            {
                return s.Get().Cast<ManagementObject>().FirstOrDefault();
            }
        }
    }

    public class TopologyNode
    {
        public string Text { get; set; }
        public string Kind { get; set; }
        public System.Collections.Generic.List<TopologyNode> Children { get; set; } = new System.Collections.Generic.List<TopologyNode>();
    }
}