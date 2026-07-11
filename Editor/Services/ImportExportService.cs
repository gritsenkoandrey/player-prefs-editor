using System;
using System.Collections.Generic;
using System.IO;
using PlayerPrefsEditor.Editor.Providers;
using UnityEditor;
using UnityEngine;

namespace PlayerPrefsEditor.Editor.Services
{
    public static class ImportExportService
    {
        public static void Export(List<PrefItem> prefsToExport)
        {
            if (prefsToExport == null || prefsToExport.Count == 0)
            {
                EditorUtility.DisplayDialog("Export Empty", "There are no PlayerPrefs to export in the current view.", "OK");
                
                return;
            }

            string path = EditorUtility.SaveFilePanel("Export PlayerPrefs", "", "PlayerPrefsExport.json", "json");
            
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            PrefsExportData data = new ();
            
            foreach (PrefItem pref in prefsToExport)
            {
                data.items.Add(new () 
                {
                    key = pref.key,
                    type = (int)pref.type,
                    value = pref.value
                });
            }

            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(path, json);
                EditorUtility.DisplayDialog("Export Successful", $"Successfully exported {prefsToExport.Count} keys to:\n{path}", "OK");
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to export PlayerPrefs: {exception.Message}");
                EditorUtility.DisplayDialog("Export Failed", "An error occurred while exporting. Check the console for details.", "OK");
            }
        }

        public static void Import(Action onImportComplete)
        {
            string path = EditorUtility.OpenFilePanel("Import PlayerPrefs", "", "json");
            
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            if (!EditorUtility.DisplayDialog("Import PlayerPrefs", "Importing will overwrite existing keys with the same name. Do you want to continue?", "Yes, Import", "Cancel"))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(path);
                PrefsExportData data = JsonUtility.FromJson<PrefsExportData>(json);

                if (data?.items == null)
                {
                    EditorUtility.DisplayDialog("Import Failed", "The selected file is not a valid PlayerPrefs export.", "OK");
                    
                    return;
                }

                int importedCount = 0;
                
                foreach (PrefExportItem item in data.items)
                {
                    PrefType type = (PrefType)item.type;
                    
                    switch (type)
                    {
                        case PrefType.Int:
                            if (int.TryParse(item.value, out int intVal))
                            {
                                PlayerPrefs.SetInt(item.key, intVal);
                                importedCount++;
                            }
                            break;
                        case PrefType.Float:
                            if (float.TryParse(item.value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float floatVal))
                            {
                                PlayerPrefs.SetFloat(item.key, floatVal);
                                importedCount++;
                            }
                            break;
                        case PrefType.String:
                            PlayerPrefs.SetString(item.key, item.value);
                            importedCount++;
                            break;
                        case PrefType.Unknown: 
                            break;
                    }
                }

                PlayerPrefs.Save();
                EditorUtility.DisplayDialog("Import Successful", $"Successfully imported {importedCount} keys from the file.", "OK");
                onImportComplete?.Invoke();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Error importing PlayerPrefs: {exception.Message}");
                EditorUtility.DisplayDialog("Import Failed", "An error occurred while importing. Check the console for details.", "OK");
            }
        }
    }
}