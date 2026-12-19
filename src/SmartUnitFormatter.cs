using System;

namespace SmartScaleExplorer
{
    public static class SmartUnitFormatter
    {
        private static readonly string[] DecUnits = { "B", "KB", "MB", "GB", "TB", "PB" };
        private static readonly string[] BinUnits = { "B", "KiB", "MiB", "GiB", "TiB", "PiB" };

        public static string Format(long bytes, bool useBinary = false)
        {
            if (bytes <= 0) return "0 B";
            double div = useBinary ? 1024.0 : 1000.0;
            string[] units = useBinary ? BinUnits : DecUnits;
            double val = bytes;
            int idx = 0;
            while (val >= 1000.0 && idx < units.Length - 1)
            {
                val /= div;
                idx++;
            }
            return idx == 0 ? $"{bytes} B" : $"{val:0.00} {units[idx]}";
        }
    }
}
