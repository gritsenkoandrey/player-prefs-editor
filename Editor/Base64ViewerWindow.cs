using System;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayerPrefsEditor.Editor
{
    public sealed class Base64ViewerWindow : EditorWindow
    {
        private string _key;
        private string _originalBase64;
        private Action<string> _onSave;
        private TextField _decodedField;

        public static void ShowDialog(string key, string base64, string initialDecoded, Action<string> onSave)
        {
            Base64ViewerWindow wnd = GetWindow<Base64ViewerWindow>(true, $"Base64 Decoder: {key}", true);
            wnd._key = key;
            wnd._originalBase64 = base64;
            wnd._onSave = onSave;
            wnd.minSize = new (450, 380);
            wnd.Populate(initialDecoded);
            wnd.ShowUtility();
        }

        private void Populate(string decodedText)
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            root.style.paddingTop = 10;
            root.style.paddingLeft = 10;
            root.style.paddingRight = 10;
            root.style.paddingBottom = 10;

            Label titleLabel = new ($"Decoded Content for '{_key}':")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 6
                }
            };
            root.Add(titleLabel);

            _decodedField = new ()
            {
                multiline = true,
                value = decodedText,
                style =
                {
                    flexGrow = 1,
                    marginBottom = 10
                }
            };

            ScrollView scrollView = new ()
            {
                style =
                {
                    flexGrow = 1,
                    borderBottomWidth = 1,
                    borderTopWidth = 1,
                    borderLeftWidth = 1,
                    borderRightWidth = 1,
                    borderBottomColor = Color.gray,
                    borderTopColor = Color.gray,
                    borderLeftColor = Color.gray,
                    borderRightColor = Color.gray,
                    marginBottom = 10
                }
            };
            scrollView.Add(_decodedField);
            root.Add(scrollView);

            VisualElement btnContainer = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    justifyContent = Justify.FlexEnd,
                    flexShrink = 0
                }
            };

            Button cancelBtn = new (Close)
            {
                text = "Cancel",
                style = { width = 80, marginRight = 10 }
            };

            Button saveBtn = new (OnSaveClicked)
            {
                text = "Encode & Save",
                style =
                {
                    width = 120,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    backgroundColor = new Color(0.2f, 0.6f, 0.2f),
                    color = Color.white
                }
            };

            btnContainer.Add(cancelBtn);
            btnContainer.Add(saveBtn);

            root.Add(btnContainer);
        }

        private void OnSaveClicked()
        {
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(_decodedField.value ?? "");
                string encoded = Convert.ToBase64String(bytes);
                _onSave?.Invoke(encoded);
                Close();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to encode Base64 string: {exception.Message}");
                EditorUtility.DisplayDialog("Error", "Failed to encode text to Base64.", "OK");
            }
        }
    }
}
