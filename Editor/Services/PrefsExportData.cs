using System;
using System.Collections.Generic;

namespace PlayerPrefsEditor.Editor.Services
{
    [Serializable]
    public class PrefsExportData
    {
        public List<PrefExportItem> items = new ();
    }
}