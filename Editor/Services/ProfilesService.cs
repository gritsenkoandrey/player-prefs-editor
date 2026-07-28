using System;
using System.Collections.Generic;
using System.IO;
using PlayerPrefsEditor.Editor.Providers;
using UnityEditor;
using UnityEngine;

namespace PlayerPrefsEditor.Editor.Services
{
    public static class ProfilesService
    {
        private const string PROFILES_FOLDER = "UserSettings/PlayerPrefsProfiles";

        private static string GetProfilesDirectory()
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            string fullPath = Path.Combine(projectRoot, PROFILES_FOLDER);

            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
            }

            return fullPath;
        }

        public static List<string> GetProfileNames()
        {
            List<string> profileNames = new ();
            string directory = GetProfilesDirectory();

            if (Directory.Exists(directory))
            {
                string[] files = Directory.GetFiles(directory, "*.json");

                foreach (string file in files)
                {
                    profileNames.Add(Path.GetFileNameWithoutExtension(file));
                }

                profileNames.Sort(StringComparer.OrdinalIgnoreCase);
            }

            return profileNames;
        }

        public static bool SaveProfile(string profileName, IEnumerable<PrefItem> items)
        {
            if (string.IsNullOrWhiteSpace(profileName))
            {
                Debug.LogError("Profile name cannot be empty.");

                return false;
            }

            string directory = GetProfilesDirectory();
            string filePath = Path.Combine(directory, $"{profileName.Trim()}.json");

            PrefsExportData data = new ();

            if (items != null)
            {
                foreach (PrefItem pref in items)
                {
                    data.items.Add(new ()
                    {
                        key = pref.key,
                        type = (int)pref.type,
                        value = pref.value
                    });
                }
            }

            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(filePath, json);

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to save profile '{profileName}': {exception.Message}");

                return false;
            }
        }

        public static bool LoadProfile(string profileName, bool clearExisting)
        {
            if (string.IsNullOrWhiteSpace(profileName))
            {
                return false;
            }

            string directory = GetProfilesDirectory();
            string filePath = Path.Combine(directory, $"{profileName.Trim()}.json");

            if (!File.Exists(filePath))
            {
                EditorUtility.DisplayDialog("Error", $"Profile '{profileName}' was not found.", "OK");

                return false;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                PrefsExportData data = JsonUtility.FromJson<PrefsExportData>(json);

                if (data?.items == null)
                {
                    EditorUtility.DisplayDialog("Error", $"Profile '{profileName}' is invalid or corrupted.", "OK");

                    return false;
                }

                if (clearExisting)
                {
                    PlayerPrefs.DeleteAll();
                }

                foreach (PrefExportItem item in data.items)
                {
                    PrefType type = (PrefType)item.type;

                    switch (type)
                    {
                        case PrefType.Int:
                            if (int.TryParse(item.value, out int intVal))
                            {
                                PlayerPrefs.SetInt(item.key, intVal);
                            }
                            break;
                        case PrefType.Float:
                            if (float.TryParse(item.value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float floatVal))
                            {
                                PlayerPrefs.SetFloat(item.key, floatVal);
                            }
                            break;
                        case PrefType.String:
                            PlayerPrefs.SetString(item.key, item.value ?? "");
                            break;
                    }
                }

                PlayerPrefs.Save();

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Error loading profile '{profileName}': {exception.Message}");
                EditorUtility.DisplayDialog("Error", $"Failed to load profile '{profileName}'. Check console for details.", "OK");

                return false;
            }
        }

        public static bool DeleteProfile(string profileName)
        {
            if (string.IsNullOrWhiteSpace(profileName))
            {
                return false;
            }

            string directory = GetProfilesDirectory();
            string filePath = Path.Combine(directory, $"{profileName.Trim()}.json");

            if (File.Exists(filePath))
            {
                try
                {
                    File.Delete(filePath);

                    return true;
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Failed to delete profile '{profileName}': {exception.Message}");

                    return false;
                }
            }

            return false;
        }

        public static void OpenProfilesFolder()
        {
            string directory = GetProfilesDirectory();
            EditorUtility.RevealInFinder(directory);
        }
    }
}
