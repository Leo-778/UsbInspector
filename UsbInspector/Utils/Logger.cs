using System;

namespace UsbInspector.Utils
{
    public static class Logger
    {
        private static NLog.Logger _logger;
        static Logger()
        {
            try
            {
                _logger = NLog.LogManager.GetCurrentClassLogger();
            }
            catch { }
        }
        public static void Info(string msg) { try { _logger?.Info(msg); } catch { } }
        public static void Error(string msg, Exception ex = null) { try { _logger?.Error(ex, msg); } catch { } }
        public static void Warn(string msg) { try { _logger?.Warn(msg); } catch { } }
        public static void Flush() { try { NLog.LogManager.Flush(); } catch { } }
    }
}