using System;
using System.Diagnostics;
using System.Linq;
using UsbInspector.Models;

namespace UsbInspector.Utils
{
    public static class IpHelpers
    {
        public static string ChooseBestIp(UsbNetworkAdapterInfo row)
        {
            if (row == null) return null;
            var v4 = row.IPv4Addresses?.FirstOrDefault(ip => !ip.StartsWith("169.254."));
            if (!string.IsNullOrEmpty(v4)) return v4;
            var v6 = row.IPv6Addresses?.FirstOrDefault(ip => !ip.StartsWith("fe80", StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(v6)) return v6;
            return row.IPAddresses?.FirstOrDefault();
        }

        public static string RunIpConfigAll()
        {
            var psi = new ProcessStartInfo
            {
                FileName = "ipconfig",
                Arguments = "/all",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true
            };
            using (var p = Process.Start(psi))
            {
                return p.StandardOutput.ReadToEnd();
            }
        }
    }
}