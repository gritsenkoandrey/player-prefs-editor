using System.Collections.Generic;
using System.Text;
using PlayerPrefsEditor.Editor.Providers;

namespace PlayerPrefsEditor.Editor.Services
{
    public struct PrefsStats
    {
        public int totalCount;
        public int projectCount;
        public int systemCount;
        public int intCount;
        public int floatCount;
        public int stringCount;
        public int jsonCount;
        public long totalBytes;

        public readonly string GetFormattedSize()
        {
            if (totalBytes < 1024)
            {
                return $"{totalBytes} B";
            }

            if (totalBytes < 1024 * 1024)
            {
                return $"{totalBytes / 1024f:F1} KB";
            }

            return $"{totalBytes / (1024f * 1024f):F2} MB";
        }
    }

    public static class PrefsStatsService
    {
        public static PrefsStats CalculateStats(IEnumerable<PrefItem> prefs)
        {
            PrefsStats stats = new ();

            if (prefs == null)
            {
                return stats;
            }

            foreach (PrefItem item in prefs)
            {
                stats.totalCount++;

                if (item.category == PrefCategory.Project)
                {
                    stats.projectCount++;
                }
                else
                {
                    stats.systemCount++;
                }

                switch (item.type)
                {
                    case PrefType.Int:
                        stats.intCount++;
                        stats.totalBytes += 4;
                        break;
                    case PrefType.Float:
                        stats.floatCount++;
                        stats.totalBytes += 4;
                        break;
                    case PrefType.String:
                        stats.stringCount++;
                        if (IsJson(item.value))
                        {
                            stats.jsonCount++;
                        }
                        break;
                }

                if (!string.IsNullOrEmpty(item.key))
                {
                    stats.totalBytes += Encoding.UTF8.GetByteCount(item.key);
                }

                if (!string.IsNullOrEmpty(item.value) && item.type == PrefType.String)
                {
                    stats.totalBytes += Encoding.UTF8.GetByteCount(item.value);
                }
            }

            return stats;
        }

        private static bool IsJson(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return false;
            }

            str = str.Trim();

            return str.StartsWith("{") && str.EndsWith("}") || str.StartsWith("[") && str.EndsWith("]");
        }
    }
}
