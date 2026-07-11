using PlayerPrefsEditor.Editor.Providers;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayerPrefsEditor.Editor
{
    public sealed class AddKeyWindow : EditorWindow
    {
        private PlayerPrefsWindow _parentWindow;
        private TextField _keyField;
        private EnumField _typeField;
        private TextField _valueField;

        public static void ShowDialog(PlayerPrefsWindow parent)
        {
            AddKeyWindow wnd = GetWindow<AddKeyWindow>(true, "Add New PlayerPref", true);
            wnd._parentWindow = parent;
            wnd.minSize = new (300, 150);
            wnd.maxSize = new (300, 150);
            wnd.ShowUtility();
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingTop = 10;
            root.style.paddingLeft = 10;
            root.style.paddingRight = 10;
            root.style.paddingBottom = 10;

            _keyField = new ("key Name:");
            root.Add(_keyField);

            _typeField = new ("type:", PrefType.String);
            _typeField.Init(PrefType.String); 
            root.Add(_typeField);

            _valueField = new ("value:");
            root.Add(_valueField);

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
                style = { width = 80 }
            };
            
            Button addBtn = new (OnAddClicked)
            {
                text = "Add", style =
                {
                    width = 80, 
                    unityFontStyleAndWeight = FontStyle.Bold
                }
            };
            
            btnContainer.Add(cancelBtn);
            btnContainer.Add(addBtn);
            
            root.Add(btnContainer);
        }

        private void OnAddClicked()
        {
            string key = _keyField.value?.Trim();
            
            if (string.IsNullOrEmpty(key))
            {
                EditorUtility.DisplayDialog("Error", "key name cannot be empty.", "OK");
                
                return;
            }

            PrefType type = (PrefType)_typeField.value;
            
            if (type == PrefType.Unknown)
            {
                type = PrefType.String;
            }

            string value = _valueField.value ?? "";

            if (_parentWindow != null)
            {
                _parentWindow.AddNewKey(key, type, value);
            }
            
            Close();
        }
    }
}