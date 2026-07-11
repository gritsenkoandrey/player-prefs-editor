using System;

namespace PlayerPrefsEditor.Editor.Services
{
    [Serializable]
    public class PrefExportItem
    {
        public string key;
        public int type;
        public string value;
    }
}