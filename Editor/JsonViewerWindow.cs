using System;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayerPrefsEditor.Editor
{
    public sealed class JsonViewerWindow : EditorWindow
    {
        private string _key;
        private Action<string> _onSave;
        private TextField _textField;

        public static void ShowDialog(string key, string json, Action<string> onSave)
        {
            JsonViewerWindow wnd = GetWindow<JsonViewerWindow>(true, $"JSON Viewer: {key}", true);
            wnd._key = key;
            wnd._onSave = onSave;
            wnd.minSize = new (400, 400);
            wnd.Populate(json);
            wnd.ShowUtility();
        }

        private void Populate(string json)
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            root.style.paddingTop = 10;
            root.style.paddingLeft = 10;
            root.style.paddingRight = 10;
            root.style.paddingBottom = 10;

            string formattedJson = FormatJson(json);

            _textField = new ()
            {
                multiline = true,
                value = formattedJson,
                style =
                {
                    flexGrow = 1
                }
            };

            _textField.RegisterCallback<GeometryChangedEvent>(e => 
            {
                VisualElement textInput = _textField.Q(TextInputBaseField<string>.textInputUssName);
                
                if (textInput != null)
                {
                    textInput.style.flexGrow = 1;
                }
            });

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

            scrollView.Add(_textField);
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
            
            Button formatBtn = new (() => { _textField.value = FormatJson(_textField.value); })
            {
                text = "Format", style =
                {
                    width = 80, 
                    marginRight = 10
                }
            };
            Button minifyBtn = new (() => { _textField.value = MinifyJson(_textField.value); })
            {
                text = "Minify", 
                style =
                {
                    width = 80, 
                    marginRight = 10
                }
            };
            Button cancelBtn = new (Close)
            {
                text = "Cancel", 
                style = { width = 80, 
                    marginRight = 10 }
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
            
            btnContainer.Add(formatBtn);
            btnContainer.Add(minifyBtn);
            btnContainer.Add(cancelBtn);
            btnContainer.Add(saveBtn);
            
            root.Add(btnContainer);
        }

        private void OnSaveClicked()
        {
            string minified = MinifyJson(_textField.value);
            _onSave?.Invoke(minified);
            Close();
        }

        private static string FormatJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return "";
            try
            {
                int indent = 0;
                bool quoted = false;
                StringBuilder sb = new ();
                for (int i = 0; i < json.Length; i++)
                {
                    char ch = json[i];
                    switch (ch)
                    {
                        case '{':
                        case '[':
                            sb.Append(ch);
                            if (!quoted)
                            {
                                sb.AppendLine();
                                indent++;
                                sb.Append(new string(' ', indent * 4));
                            }
                            break;
                        case '}':
                        case ']':
                            if (!quoted)
                            {
                                sb.AppendLine();
                                indent--;
                                sb.Append(new string(' ', indent * 4));
                            }
                            sb.Append(ch);
                            break;
                        case '"':
                            sb.Append(ch);
                            bool escaped = false;
                            int index = i;
                            while (index > 0 && json[--index] == '\\') escaped = !escaped;
                            if (!escaped) quoted = !quoted;
                            break;
                        case ',':
                            sb.Append(ch);
                            if (!quoted)
                            {
                                sb.AppendLine();
                                sb.Append(new string(' ', indent * 4));
                            }
                            break;
                        case ':':
                            sb.Append(ch);
                            if (!quoted) sb.Append(" ");
                            break;
                        default:
                            if (!quoted && char.IsWhiteSpace(ch)) continue;
                            sb.Append(ch);
                            break;
                    }
                }
                return sb.ToString();
            }
            catch
            {
                return json;
            }
        }

        private static string MinifyJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return "";
            }
            
            bool quoted = false;
            
            StringBuilder sb = new ();
            
            for (int i = 0; i < json.Length; i++)
            {
                char ch = json[i];
                
                switch (ch)
                {
                    case '"':
                        sb.Append(ch);
                        bool escaped = false;
                        int index = i;
                        while (index > 0 && json[--index] == '\\') escaped = !escaped;
                        if (!escaped)
                        {
                            quoted = !quoted;
                        }
                        break;
                    default:
                        if (!quoted && char.IsWhiteSpace(ch))
                        {
                            continue;
                        }
                        sb.Append(ch);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}