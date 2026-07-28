using System;
using System.Collections.Generic;
using PlayerPrefsEditor.Editor.Providers;
using PlayerPrefsEditor.Editor.Services;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayerPrefsEditor.Editor
{
    public sealed class SaveProfileWindow : EditorWindow
    {
        private TextField _profileNameField;
        private List<PrefItem> _currentPrefs;
        private Action _onSavedCallback;

        public static void ShowDialog(List<PrefItem> currentPrefs, Action onSavedCallback)
        {
            SaveProfileWindow wnd = GetWindow<SaveProfileWindow>(true, "Save Profile / Snapshot", true);
            wnd._currentPrefs = currentPrefs;
            wnd._onSavedCallback = onSavedCallback;
            wnd.minSize = new (320, 110);
            wnd.maxSize = new (320, 110);
            wnd.ShowUtility();
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingTop = 10;
            root.style.paddingLeft = 10;
            root.style.paddingRight = 10;
            root.style.paddingBottom = 10;

            _profileNameField = new ("Profile Name:")
            {
                value = "New_Profile"
            };
            
            root.Add(_profileNameField);

            VisualElement spacer = new ()
            {
                style =
                {
                    flexGrow = 1
                }
            };
            root.Add(spacer);

            VisualElement btnContainer = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    justifyContent = Justify.FlexEnd
                }
            };

            Button cancelBtn = new (Close)
            {
                text = "Cancel",
                style = { width = 80, marginRight = 8 }
            };

            Button saveBtn = new (OnSaveClicked)
            {
                text = "Save",
                style =
                {
                    width = 80,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    backgroundColor = new Color(0.2f, 0.6f, 0.2f),
                    color = Color.white
                }
            };

            btnContainer.Add(cancelBtn);
            btnContainer.Add(saveBtn);

            root.Add(btnContainer);

            _profileNameField.schedule.Execute(() =>
            {
                _profileNameField.Focus();
                _profileNameField.SelectAll();
            }).StartingIn(10);
        }

        private void OnSaveClicked()
        {
            string profileName = _profileNameField.value?.Trim();

            if (string.IsNullOrEmpty(profileName))
            {
                EditorUtility.DisplayDialog("Error", "Profile name cannot be empty.", "OK");

                return;
            }

            List<string> existingProfiles = ProfilesService.GetProfileNames();

            if (existingProfiles.Contains(profileName))
            {
                if (!EditorUtility.DisplayDialog(
                    "Overwrite Profile", 
                    $"A profile named '{profileName}' already exists. Overwrite it?", 
                    "Yes, Overwrite", 
                    "Cancel"))
                {
                    return;
                }
            }

            if (ProfilesService.SaveProfile(profileName, _currentPrefs))
            {
                _onSavedCallback?.Invoke();
                Close();
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Failed to save profile. Check console for details.", "OK");
            }
        }
    }
}
