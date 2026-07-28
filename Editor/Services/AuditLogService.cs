using System;
using System.Collections.Generic;
using PlayerPrefsEditor.Editor.Providers;

namespace PlayerPrefsEditor.Editor.Services
{
    public enum PrefChangeType
    {
        Added,
        Modified,
        Deleted
    }

    public struct PrefChangeEvent
    {
        public DateTime timestamp;
        public string key;
        public PrefChangeType changeType;
        public string oldValue;
        public string newValue;
    }

    public static class AuditLogService
    {
        private static readonly List<PrefChangeEvent> _logEntries = new ();
        private static readonly Dictionary<string, double> _recentChanges = new ();
        private const int MAX_LOG_ENTRIES = 200;

        public static event Action OnLogUpdated;

        public static IReadOnlyList<PrefChangeEvent> LogEntries => _logEntries;

        public static bool IsRecentlyChanged(string key, double currentTime, double highlightDurationSeconds = 2.5)
        {
            if (_recentChanges.TryGetValue(key, out double changeTime))
            {
                if (currentTime - changeTime <= highlightDurationSeconds)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool HasRecentChanges(double currentTime, double highlightDurationSeconds = 2.5)
        {
            foreach (KeyValuePair<string, double> kvp in _recentChanges)
            {
                if (currentTime - kvp.Value <= highlightDurationSeconds)
                {
                    return true;
                }
            }

            return false;
        }

        public static void TrackChanges(List<PrefItem> oldList, List<PrefItem> newList, double currentTime)
        {
            Dictionary<string, PrefItem> oldDict = new ();
            if (oldList != null)
            {
                foreach (PrefItem item in oldList)
                {
                    oldDict[item.key] = item;
                }
            }

            Dictionary<string, PrefItem> newDict = new ();
            if (newList != null)
            {
                foreach (PrefItem item in newList)
                {
                    newDict[item.key] = item;
                }
            }

            bool entriesAdded = false;

            if (newList != null)
            {
                foreach (PrefItem newItem in newList)
                {
                    if (!oldDict.TryGetValue(newItem.key, out PrefItem oldItem))
                    {
                        AddEntry(new ()
                        {
                            timestamp = DateTime.Now,
                            key = newItem.key,
                            changeType = PrefChangeType.Added,
                            oldValue = null,
                            newValue = newItem.value
                        });
                        _recentChanges[newItem.key] = currentTime;
                        entriesAdded = true;
                    }
                    else if (oldItem.value != newItem.value)
                    {
                        AddEntry(new ()
                        {
                            timestamp = DateTime.Now,
                            key = newItem.key,
                            changeType = PrefChangeType.Modified,
                            oldValue = oldItem.value,
                            newValue = newItem.value
                        });
                        _recentChanges[newItem.key] = currentTime;
                        entriesAdded = true;
                    }
                }
            }

            if (oldList != null)
            {
                foreach (PrefItem oldItem in oldList)
                {
                    if (!newDict.ContainsKey(oldItem.key))
                    {
                        AddEntry(new ()
                        {
                            timestamp = DateTime.Now,
                            key = oldItem.key,
                            changeType = PrefChangeType.Deleted,
                            oldValue = oldItem.value,
                            newValue = null
                        });
                        _recentChanges[oldItem.key] = currentTime;
                        entriesAdded = true;
                    }
                }
            }

            if (entriesAdded)
            {
                OnLogUpdated?.Invoke();
            }
        }

        public static void LogManualChange(string key, PrefChangeType changeType, string oldValue, string newValue, double currentTime)
        {
            AddEntry(new ()
            {
                timestamp = DateTime.Now,
                key = key,
                changeType = changeType,
                oldValue = oldValue,
                newValue = newValue
            });
            _recentChanges[key] = currentTime;
            OnLogUpdated?.Invoke();
        }

        private static void AddEntry(PrefChangeEvent evt)
        {
            _logEntries.Insert(0, evt);

            if (_logEntries.Count > MAX_LOG_ENTRIES)
            {
                _logEntries.RemoveAt(_logEntries.Count - 1);
            }
        }

        public static void ClearLog()
        {
            _logEntries.Clear();
            _recentChanges.Clear();
            OnLogUpdated?.Invoke();
        }
    }
}
