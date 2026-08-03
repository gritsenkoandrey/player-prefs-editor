using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PlayerPrefsEditor.Editor.Providers
{
    public static class PlayerPrefsProvider
    {
        public static List<PrefItem> GetAllPrefs()
        {
            List<PrefItem> list = new ();
            
#if UNITY_EDITOR_WIN
            list = GetWindowsPrefs();
#elif UNITY_EDITOR_OSX
            list = GetMacPrefs();
#else
            Debug.LogWarning("Advanced PlayerPrefs Editor: Fetching all keys is currently only supported on Windows and macOS.");
#endif
            return list;
        }

#if UNITY_EDITOR_WIN
        private static List<PrefItem> GetWindowsPrefs()
        {
            List<PrefItem> list = new ();
            string companyName = PlayerSettings.companyName;
            string productName = PlayerSettings.productName;
            string regKeyPath = $@"Software\Unity\UnityEditor\{companyName}\{productName}";

            using Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(regKeyPath);
            
            if (key == null)
            {
                return list;
            }

            foreach (string valueName in key.GetValueNames())
            {
                int hashIndex = valueName.LastIndexOf("_h", StringComparison.InvariantCulture);
                string actualKey = hashIndex > 0 ? valueName.Substring(0, hashIndex) : valueName;

                object regValue = key.GetValue(valueName);
                PrefType type = PrefType.Unknown;
                string displayValue = "";

                if (regValue is byte[])
                {
                    type = PrefType.String;
                    displayValue = PlayerPrefs.GetString(actualKey, "");
                }
                else if (regValue is int)
                {
                    if (PlayerPrefs.GetInt(actualKey, 0) == PlayerPrefs.GetInt(actualKey, 1))
                    {
                        type = PrefType.Int;
                        displayValue = PlayerPrefs.GetInt(actualKey, 0).ToString();
                    }
                    else if (Mathf.Approximately(PlayerPrefs.GetFloat(actualKey, 0f), PlayerPrefs.GetFloat(actualKey, 1f)))
                    {
                        type = PrefType.Float;
                        displayValue = PlayerPrefs.GetFloat(actualKey, 0f).ToString("G");
                    }
                }

                if (type != PrefType.Unknown)
                {
                    PrefCategory category = IsSystemKey(actualKey) ? PrefCategory.System : PrefCategory.Project;
                    
                    list.Add(new ()
                    {
                        key = actualKey, 
                        type = type, 
                        value = displayValue, 
                        category = category
                    });
                }
            }
            return list;
        }
#endif

#if UNITY_EDITOR_OSX
        private static List<PrefItem> GetMacPrefs()
        {
            List<PrefItem> list = new ();
            string companyName = PlayerSettings.companyName;
            string productName = PlayerSettings.productName;
            
            string homeDir = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            string plistPath = System.IO.Path.Combine(homeDir, "Library", "Preferences", $"unity.{companyName}.{productName}.plist");

            if (!System.IO.File.Exists(plistPath))
            {
                Debug.LogWarning($"PlayerPrefs plist file not found at: {plistPath}");
                return list;
            }

            try
            {
                System.Diagnostics.ProcessStartInfo psi = new ()
                {
                    FileName = "plutil",
                    Arguments = $"-convert xml1 -o - \"{plistPath}\"",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using System.Diagnostics.Process process = System.Diagnostics.Process.Start(psi);
                if (process == null)
                {
                    return list;
                }
                string xmlOutput = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                System.Xml.XmlDocument xmlDoc = new ();
                xmlDoc.LoadXml(xmlOutput);

                System.Xml.XmlNode dictNode = xmlDoc.SelectSingleNode("plist/dict");
                if (dictNode != null)
                {
                    for (int i = 0; i < dictNode.ChildNodes.Count; i += 2)
                    {
                        System.Xml.XmlNode keyNode = dictNode.ChildNodes[i];
                        System.Xml.XmlNode valueNode = dictNode.ChildNodes[i + 1];

                        if (keyNode.Name == "key")
                        {
                            string actualKey = keyNode.InnerText;
                            int hashIndex = actualKey.LastIndexOf("_h", StringComparison.Ordinal);
                            if (hashIndex <= 0)
                            {
                                hashIndex = actualKey.LastIndexOf("-h", StringComparison.Ordinal);
                            }
                            if (hashIndex > 0)
                            {
                                actualKey = actualKey.Substring(0, hashIndex);
                            }

                            PrefType type = PrefType.Unknown;
                            string displayValue = "";

                            if (valueNode.Name == "string" || valueNode.Name == "data")
                            {
                                type = PrefType.String;
                                displayValue = PlayerPrefs.GetString(actualKey, "");
                            }
                            else if (valueNode.Name == "integer" || valueNode.Name == "true" || valueNode.Name == "false" || valueNode.Name == "boolean")
                            {
                                type = PrefType.Int;
                                displayValue = PlayerPrefs.GetInt(actualKey, 0).ToString();
                            }
                            else if (valueNode.Name == "real")
                            {
                                type = PrefType.Float;
                                displayValue = PlayerPrefs.GetFloat(actualKey, 0f).ToString("G", System.Globalization.CultureInfo.InvariantCulture);
                            }

                            if (type == PrefType.Unknown)
                            {
                                if (PlayerPrefs.GetInt(actualKey, 0) == PlayerPrefs.GetInt(actualKey, 1))
                                {
                                    type = PrefType.Int;
                                    displayValue = PlayerPrefs.GetInt(actualKey, 0).ToString();
                                }
                                else if (Mathf.Approximately(PlayerPrefs.GetFloat(actualKey, 0f), PlayerPrefs.GetFloat(actualKey, 1f)))
                                {
                                    type = PrefType.Float;
                                    displayValue = PlayerPrefs.GetFloat(actualKey, 0f).ToString("G", System.Globalization.CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    string strVal = PlayerPrefs.GetString(actualKey, null);
                                    if (strVal != null)
                                    {
                                        type = PrefType.String;
                                        displayValue = strVal;
                                    }
                                }
                            }

                            if (type != PrefType.Unknown)
                            {
                                PrefCategory category = IsSystemKey(actualKey) ? PrefCategory.System : PrefCategory.Project;
                                    
                                list.Add(new ()
                                {
                                    key = actualKey, 
                                    type = type, 
                                    value = displayValue, 
                                    category = category
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to read Mac PlayerPrefs: {exception.Message}");
            }

            return list;
        }
#endif

        public static string GetStoragePath()
        {
            string companyName = PlayerSettings.companyName;
            string productName = PlayerSettings.productName;
#if UNITY_EDITOR_WIN
            return $@"HKEY_CURRENT_USER\Software\Unity\UnityEditor\{companyName}\{productName}";
#elif UNITY_EDITOR_OSX
            return $"~/Library/Preferences/unity.{companyName}.{productName}.plist";
#else
            return "Unsupported Platform";
#endif
        }

        public static string GetPlatformIconName()
        {
#if UNITY_EDITOR_WIN
            return "BuildSettings.Standalone.Small";
#elif UNITY_EDITOR_OSX
            return "BuildSettings.Standalone.Small";
#else
            return "BuildSettings.Standalone.Small";
#endif
        }

        private static bool IsSystemKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }
            
            string lowerKey = key.ToLowerInvariant();
            
            return lowerKey.StartsWith("unity.") || 
                   lowerKey.StartsWith("unitygraphicsquality") ||
                   lowerKey.StartsWith("unitycloud") ||
                   lowerKey.StartsWith("crashes");
        }
    }
}