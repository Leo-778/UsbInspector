using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using UsbInspector.Services;
using UsbInspector.Utils;

namespace UsbInspector
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] rawArgs)
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                Logger.Error("UnhandledException", ex);
                try { Logger.Flush(); } catch { }
            };

            var args = Args.Parse(rawArgs ?? new string[0]);

            if (args.Has("cli"))
            {
                try
                {
                    DoCli(args);
                    Logger.Info("CLI completed.");
                }
                catch (Exception ex)
                {
                    Logger.Error("CLI failed", ex);
                    Environment.ExitCode = 1;
                }
                finally { Logger.Flush(); }
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        private static void DoCli(Args args)
        {
            var svc = new UsbQueryService();

            var onlyConn = args.Has("filter-connected");
            var onlyHasIp = args.Has("filter-hasip");
            var target = (args["export"] ?? "all").ToLowerInvariant(); // network|usb|all
            var fmt = (args["format"] ?? "json").ToLowerInvariant();   // json|csv
            var outPath = args["out"] ?? Path.Combine(Environment.CurrentDirectory, "export." + (fmt == "csv" ? "csv" : "json"));

            if (fmt != "json" && fmt != "csv") fmt = "json";

            if (target == "network" || target == "all")
            {
                var nets = svc.GetUsbNetworkAdapters(onlyConn, onlyHasIp);
                WriteOut(outPath, "network", nets, fmt);
            }
            if (target == "usb" || target == "all")
            {
                var usbs = svc.GetUsbNonNetworkUsbDevices();
                WriteOut(outPath, "usb", usbs, fmt);
            }
        }

        private static void WriteOut(string outPath, string section, object data, string fmt)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            if (fmt == "json")
            {
                var ser = new System.Web.Script.Serialization.JavaScriptSerializer();
                var text = ser.Serialize(data);
                if (section == "network" || !File.Exists(outPath))
                    File.WriteAllText(outPath, "{\"" + section + "\":" + text + "}", Encoding.UTF8);
                else
                {
                    var prev = File.ReadAllText(outPath, Encoding.UTF8);
                    prev = prev.TrimEnd('}');
                    var add = ",\"" + section + "\":" + text + "}";
                    File.WriteAllText(outPath, prev + add, Encoding.UTF8);
                }
                Logger.Info($"Wrote JSON to {outPath} ({section})");
            }
            else // csv (append)
            {
                var csv = CsvUtil.ToCsv(data);
                var p = outPath;
                if (File.Exists(p)) File.AppendAllText(p, Environment.NewLine);
                File.AppendAllText(p, csv, Encoding.UTF8);
                Logger.Info($"Appended CSV to {outPath} ({section})");
            }
        }
    }

    internal static class CsvUtil
    {
        public static string ToCsv(object data)
        {
            if (data is System.Collections.IEnumerable e)
            {
                var sb = new StringBuilder();
                bool headerWritten = false;
                foreach (var it in e)
                {
                    var cols = it.GetType().GetProperties();
                    if (!headerWritten)
                    {
                        sb.AppendLine(string.Join(",", Array.ConvertAll(cols, c => Quote(c.Name))));
                        headerWritten = true;
                    }
                    sb.AppendLine(string.Join(",", Array.ConvertAll(cols, c => Quote(Convert.ToString(c.GetValue(it, null) ?? "")))));
                }
                return sb.ToString();
            }
            return "";
        }
        private static string Quote(string s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
    }
}