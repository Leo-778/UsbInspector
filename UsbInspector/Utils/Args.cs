using System;
using System.Collections.Generic;

namespace UsbInspector.Utils
{
    public class Args
    {
        private readonly Dictionary<string, string> _kv = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _flags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public bool Has(string key) => _flags.Contains(key) || _kv.ContainsKey(key);
        public string this[string key] => _kv.TryGetValue(key, out var v) ? v : null;

        public static Args Parse(string[] args)
        {
            var a = new Args();
            for (int i = 0; i < args.Length; i++)
            {
                var s = args[i];
                if (s.StartsWith("--"))
                {
                    var eq = s.IndexOf('=');
                    if (eq > 2)
                    {
                        var k = s.Substring(2, eq - 2);
                        var v = s.Substring(eq + 1);
                        a._kv[k] = v;
                    }
                    else
                    {
                        var k = s.Substring(2);
                        string v = null;
                        if (i + 1 < args.Length && !args[i+1].StartsWith("--"))
                        {
                            v = args[++i];
                            a._kv[k] = v;
                        }
                        else
                        {
                            a._flags.Add(k);
                        }
                    }
                }
            }
            return a;
        }
    }
}