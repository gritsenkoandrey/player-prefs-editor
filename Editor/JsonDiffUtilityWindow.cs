using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayerPrefsEditor.Editor
{
    public sealed class JsonDiffUtilityWindow : EditorWindow
    {
        private TextField _leftJsonField;
        private TextField _rightJsonField;
        private ScrollView _leftDiffScrollView;
        private ScrollView _rightDiffScrollView;
        private VisualElement _editorContainer;
        private VisualElement _diffContainer;
        private Label _statusLabel;
        private Button _toggleViewButton;
        private bool _isDiffViewActive;

        [MenuItem("Tools/Utils/JSON Diff & Minifier")]
        public static void ShowWindow()
        {
            JsonDiffUtilityWindow window = GetWindow<JsonDiffUtilityWindow>("JSON Diff & Format");
            window.minSize = new (850, 550);
        }

        private void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingTop = 8;
            root.style.paddingBottom = 8;
            root.style.paddingLeft = 8;
            root.style.paddingRight = 8;
            root.style.flexDirection = FlexDirection.Column;
            VisualElement toolbar = CreateToolbar();
            root.Add(toolbar);
            
            VisualElement contentArea = new ()
            {
                style =
                {
                    flexGrow = 1,
                    flexDirection = FlexDirection.Row,
                    marginTop = 8
                }
            };
            root.Add(contentArea);
            _editorContainer = new ()
            {
                style =
                {
                    flexGrow = 1,
                    flexDirection = FlexDirection.Row
                }
            };
            
            VisualElement leftBox = new ()
            {
                style =
                {
                    flexGrow = 1,
                    marginRight = 4
                }
            };
            
            Label leftTitle = new ("JSON 1 (Left)")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 4
                }
            };
            _leftJsonField = new ()
            {
                multiline = true,
                style =
                {
                    flexGrow = 1,
                    whiteSpace = WhiteSpace.Normal
                }
            };
            leftBox.Add(leftTitle);
            leftBox.Add(_leftJsonField);
            
            VisualElement rightBox = new ()
            {
                style =
                {
                    flexGrow = 1,
                    marginLeft = 4
                }
            };

            Label rightTitle = new ("JSON 2 (Right)")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 4
                }
            };
            _rightJsonField = new ()
            {
                multiline = true,
                style =
                {
                    flexGrow = 1,
                    whiteSpace = WhiteSpace.Normal
                }
            };
            rightBox.Add(rightTitle);
            rightBox.Add(_rightJsonField);
            _editorContainer.Add(leftBox);
            _editorContainer.Add(rightBox);
            _diffContainer = new ()
            {
                style =
                {
                    flexGrow = 1,
                    flexDirection = FlexDirection.Row,
                    display = DisplayStyle.None
                }
            };

            VisualElement leftDiffBox = new ()
            {
                style =
                {
                    flexGrow = 1,
                    marginRight = 4
                }
            };

            Label leftDiffTitle = new ("JSON 1 Diff")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 4
                }
            };
            
            _leftDiffScrollView = new ()
            {
                style =
                {
                    flexGrow = 1,
                    backgroundColor = new (new Color(0.15f, 0.15f, 0.15f)),
                    borderTopWidth = 1,
                    borderBottomWidth = 1,
                    borderLeftWidth = 1,
                    borderRightWidth = 1,
                    borderTopColor = new (new Color(0.3f, 0.3f, 0.3f)),
                    borderBottomColor = new (new Color(0.3f, 0.3f, 0.3f)),
                    borderLeftColor = new (new Color(0.3f, 0.3f, 0.3f)),
                    borderRightColor = new (new Color(0.3f, 0.3f, 0.3f))
                }
            };
            
            leftDiffBox.Add(leftDiffTitle);
            leftDiffBox.Add(_leftDiffScrollView);
            
            VisualElement rightDiffBox = new ()
            {
                style =
                {
                    flexGrow = 1,
                    marginLeft = 4
                }
            };
            
            Label rightDiffTitle = new ("JSON 2 Diff")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 4
                }
            };
            
            _rightDiffScrollView = new ()
            {
                style =
                {
                    flexGrow = 1,
                    backgroundColor = new (new Color(0.15f, 0.15f, 0.15f)),
                    borderTopWidth = 1,
                    borderBottomWidth = 1,
                    borderLeftWidth = 1,
                    borderRightWidth = 1,
                    borderTopColor = new (new Color(0.3f, 0.3f, 0.3f)),
                    borderBottomColor = new (new Color(0.3f, 0.3f, 0.3f)),
                    borderLeftColor = new (new Color(0.3f, 0.3f, 0.3f)),
                    borderRightColor = new (new Color(0.3f, 0.3f, 0.3f))
                }
            };
            
            rightDiffBox.Add(rightDiffTitle);
            rightDiffBox.Add(_rightDiffScrollView);
            _diffContainer.Add(leftDiffBox);
            _diffContainer.Add(rightDiffBox);
            contentArea.Add(_editorContainer);
            contentArea.Add(_diffContainer);
            
            _statusLabel = new ("Ready")
            {
                style =
                {
                    marginTop = 6,
                    fontSize = 11,
                    color = new (Color.gray)
                }
            };
            
            root.Add(_statusLabel);
        }
        
        private VisualElement CreateToolbar()
        {
            VisualElement toolbar = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexWrap = Wrap.Wrap,
                    backgroundColor = new (new Color(0.22f, 0.22f, 0.22f)),
                    paddingTop = 4,
                    paddingBottom = 4,
                    paddingLeft = 4,
                    paddingRight = 4,
                    borderBottomLeftRadius = 4
                }
            };
            Button btnFormatLeft = new (() =>
                FormatField(_leftJsonField, "Left"))
            {
                text = "Format Left"
            };
            Button btnFormatRight = new (() =>
                FormatField(_rightJsonField, "Right"))
            {
                text = "Format Right"
            };
            Button btnFormatBoth = new (() =>
            {
                FormatField(_leftJsonField, "Left");
                FormatField(_rightJsonField, "Right");
            })
            {
                text = "Format Both"
            };
            Button btnMinifyLeft = new (() => MinifyField(_leftJsonField, "Left"))
            {
                text = "Minify Left"
            };
            Button btnMinifyRight = new (() => MinifyField(_rightJsonField, "Right"))
            {
                text = "Minify Right"
            };
            Button btnMinifyBoth = new (() =>
            {
                MinifyField(_leftJsonField, "Left");
                MinifyField(_rightJsonField, "Right");
            })
            {
                text = "Minify Both (1 Line)"
            };
            Button btnCompare = new (ExecuteDiff)
            {
                text = "🔍 Compare (Diff)",
                style =
                {
                    backgroundColor = new (new Color(0.2f, 0.45f, 0.75f)),
                    color = new (Color.white),
                    unityFontStyleAndWeight = FontStyle.Bold
                }
            };
            _toggleViewButton = new (ToggleViewMode)
            {
                text = "Switch to Diff View"
            };
            Button btnSwap = new (SwapJsons)
            {
                text = "⇄ Swap"
            };
            Button btnClear = new (ClearAll)
            {
                text = "Clear All"
            };
            toolbar.Add(btnFormatBoth);
            toolbar.Add(btnMinifyBoth);
            toolbar.Add(new Label(" | ")
            {
                style =
                {
                    alignSelf = Align.Center
                }
            });
            toolbar.Add(btnFormatLeft);
            toolbar.Add(btnMinifyLeft);
            toolbar.Add(btnFormatRight);
            toolbar.Add(btnMinifyRight);
            toolbar.Add(new Label(" | ")
            {
                style =
                {
                    alignSelf = Align.Center
                }
            });
            toolbar.Add(btnSwap);
            toolbar.Add(btnCompare);
            toolbar.Add(_toggleViewButton);
            toolbar.Add(btnClear);
            
            return toolbar;
        }

        private void FormatField(TextField field, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(field.value))
            {
                return;
            }
            try
            {
                JToken token = JToken.Parse(field.value);
                field.value = token.ToString(Formatting.Indented);
                _statusLabel.text = $"Formatted {fieldName} JSON successfully.";
            }
            catch (Exception ex)
            {
                _statusLabel.text = $"[Error {fieldName}] Invalid JSON: {ex.Message}";
            }
        }

        private void MinifyField(TextField field, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(field.value))
            {
                return;
            }
            try
            {
                JToken token = JToken.Parse(field.value);
                field.value = token.ToString(Formatting.None);
                _statusLabel.text = $"Minified {fieldName} JSON into a single line.";
            }
            catch (Exception ex)
            {
                _statusLabel.text = $"[Error {fieldName}] Invalid JSON: {ex.Message}";
            }
        }

        private void SwapJsons()
        {
            (_leftJsonField.value, _rightJsonField.value) = (_rightJsonField.value, _leftJsonField.value);

            _statusLabel.text = "Swapped Left and Right JSON.";

            if (_isDiffViewActive)
            {
                ExecuteDiff();
            }
        }

        private void ClearAll()
        {
            _leftJsonField.value = string.Empty;
            _rightJsonField.value = string.Empty;
            _leftDiffScrollView.Clear();
            _rightDiffScrollView.Clear();
            _statusLabel.text = "Cleared all fields.";
        }

        private void ToggleViewMode()
        {
            _isDiffViewActive = !_isDiffViewActive;

            if (_isDiffViewActive)
            {
                ExecuteDiff();
            }
            else
            {
                _editorContainer.style.display = DisplayStyle.Flex;
                _diffContainer.style.display = DisplayStyle.None;
                _toggleViewButton.text = "View Diff Mode";
            }
        }

        private void ExecuteDiff()
        {
            _leftDiffScrollView.Clear();
            _rightDiffScrollView.Clear();

            string leftText = _leftJsonField.value ?? string.Empty;
            string rightText = _rightJsonField.value ?? string.Empty;

            string leftFormatted = TryPrettify(leftText, out string leftError);
            string rightFormatted = TryPrettify(rightText, out string rightError);

            string[] leftLines = SplitAndNormalizeLines(leftFormatted);
            string[] rightLines = SplitAndNormalizeLines(rightFormatted);

            List<DiffEntry> diffEntries = ComputeLcsDiff(leftLines, rightLines);

            int diffCount = 0;
            Color diffBgColor = new (0.55f, 0.15f, 0.15f, 0.85f);
            Color diffTextColor = new (1f, 0.8f, 0.8f);

            foreach (DiffEntry entry in diffEntries)
            {
                bool highlightLeft = entry is {isLeftDiff: true, leftLineNum: not null};
                bool highlightRight = entry is {isRightDiff: true, rightLineNum: not null};

                VisualElement leftRow = CreateLineRow(entry.leftLineNum, entry.leftText, highlightLeft, diffBgColor, diffTextColor);
                _leftDiffScrollView.Add(leftRow);

                VisualElement rightRow = CreateLineRow(entry.rightLineNum, entry.rightText, highlightRight, diffBgColor, diffTextColor);
                _rightDiffScrollView.Add(rightRow);

                if (entry.isLeftDiff || entry.isRightDiff)
                {
                    diffCount++;
                }
            }

            _editorContainer.style.display = DisplayStyle.None;
            _diffContainer.style.display = DisplayStyle.Flex;
            _isDiffViewActive = true;
            _toggleViewButton.text = "Edit JSON Mode";

            if (leftError != null || rightError != null)
            {
                string warn = "";

                if (leftError != null)
                {
                    warn += $"Left JSON error ({leftError}). ";
                }

                if (rightError != null)
                {
                    warn += $"Right JSON error ({rightError}). ";
                }

                _statusLabel.text = $"[Warning] {warn} Compared raw text.";
            }
            else if (diffCount == 0)
            {
                _statusLabel.text = "Diff completed: Both JSONs are IDENTICAL! 🎉";
            }
            else
            {
                _statusLabel.text = $"Diff completed: Found {diffCount} line difference(s) (highlighted in RED).";
            }
        }

        private static string[] SplitAndNormalizeLines(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return Array.Empty<string>();
            }

            string[] raw = text.Split(new[]
            {
                "\r\n", "\r", "\n"
            }, StringSplitOptions.None);

            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = raw[i].TrimEnd();
            }

            return raw;
        }

        private static VisualElement CreateLineRow(int? lineNum, string text, bool isDiff, Color diffBg, Color diffText)
        {
            VisualElement row = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    paddingLeft = 4,
                    paddingRight = 4,
                    paddingTop = 2,
                    paddingBottom = 2
                }
            };

            if (isDiff)
            {
                row.style.backgroundColor = new (diffBg);
            }

            Label lineNumLabel = new (lineNum.HasValue ? lineNum.Value.ToString("D3") : "   ")
            {
                style =
                {
                    width = 35,
                    color = new (new Color(0.5f, 0.5f, 0.5f)),
                    unityFontStyleAndWeight = FontStyle.Bold
                }
            };

            Label textLabel = new (text ?? string.Empty)
            {
                style =
                {
                    flexGrow = 1,
                    whiteSpace = WhiteSpace.Normal
                }
            };

            if (isDiff)
            {
                textLabel.style.color = new (diffText);
                textLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            }

            row.Add(lineNumLabel);
            row.Add(textLabel);
            
            return row;
        }

        private static string TryPrettify(string json, out string error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(json))
            {
                return string.Empty;
            }
            try
            {
                JToken token = JToken.Parse(json);
                JToken normalized = NormalizeJToken(token);
                
                return normalized.ToString(Formatting.Indented);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                
                return json;
            }
        }

        private static JToken NormalizeJToken(JToken token)
        {
            if (token is JObject obj)
            {
                JObject sortedObj = new ();

                foreach (JProperty prop in obj.Properties().OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    sortedObj.Add(prop.Name, NormalizeJToken(prop.Value));
                }

                return sortedObj;
            }

            if (token is JArray arr)
            {
                JArray sortedArr = new ();

                foreach (JToken item in arr)
                {
                    sortedArr.Add(NormalizeJToken(item));
                }

                return sortedArr;
            }

            return token;
        }

        private static List<DiffEntry> ComputeLcsDiff(string[] left, string[] right)
        {
            int n = left.Length;
            int m = right.Length;
            int[,] dp = new int[n + 1, m + 1];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (left[i] == right[j])
                    {
                        dp[i + 1, j + 1] = dp[i, j] + 1;
                    }
                    else
                    {
                        dp[i + 1, j + 1] = Math.Max(dp[i + 1, j], dp[i, j + 1]);
                    }
                }
            }

            List<(int? lNum, string lText, int? rNum, string rText, bool isDiff)> rawDiffs = new ();

            int x = n, y = m;

            while (x > 0 || y > 0)
            {
                if (x > 0 && y > 0 && left[x - 1] == right[y - 1])
                {
                    rawDiffs.Add((x, left[x - 1], y, right[y - 1], false));
                    x--;
                    y--;
                }
                else if (y > 0 && (x == 0 || dp[x, y - 1] >= dp[x - 1, y]))
                {
                    rawDiffs.Add((null, string.Empty, y, right[y - 1], true));
                    y--;
                }
                else if (x > 0 && (y == 0 || dp[x, y - 1] < dp[x - 1, y]))
                {
                    rawDiffs.Add((x, left[x - 1], null, string.Empty, true));
                    x--;
                }
            }

            rawDiffs.Reverse();

            return PairAndAlignDiffs(rawDiffs);
        }

        private static List<DiffEntry> PairAndAlignDiffs(List<(int? lNum, string lText, int? rNum, string rText, bool isDiff)> rawDiffs)
        {
            List<DiffEntry> result = new ();
            
            int i = 0;
            
            while (i < rawDiffs.Count)
            {
                if (!rawDiffs[i].isDiff)
                {
                    result.Add(new ()
                    {
                        leftLineNum = rawDiffs[i].lNum,
                        leftText = rawDiffs[i].lText,
                        isLeftDiff = false,
                        rightLineNum = rawDiffs[i].rNum,
                        rightText = rawDiffs[i].rText,
                        isRightDiff = false
                    });

                    i++;
                }
                else
                {
                    List<(int lNum, string lText)> leftGroup = new ();
                    List<(int rNum, string rText)> rightGroup = new ();

                    while (i < rawDiffs.Count && rawDiffs[i].isDiff)
                    {
                        if (rawDiffs[i].lNum.HasValue)
                        {
                            leftGroup.Add((rawDiffs[i].lNum.Value, rawDiffs[i].lText));
                        }
                        if (rawDiffs[i].rNum.HasValue)
                        {
                            rightGroup.Add((rawDiffs[i].rNum.Value, rawDiffs[i].rText));
                        }

                        i++;
                    }

                    int maxCount = Math.Max(leftGroup.Count, rightGroup.Count);

                    for (int k = 0; k < maxCount; k++)
                    {
                        bool hasLeft = k < leftGroup.Count;
                        bool hasRight = k < rightGroup.Count;

                        result.Add(new ()
                        {
                            leftLineNum = hasLeft ? leftGroup[k].lNum : null,
                            leftText = hasLeft ? leftGroup[k].lText : string.Empty,
                            isLeftDiff = hasLeft,
                            rightLineNum = hasRight ? rightGroup[k].rNum : null,
                            rightText = hasRight ? rightGroup[k].rText : string.Empty,
                            isRightDiff = hasRight
                        });
                    }
                }
            }
            
            return result;
        }

        private struct DiffEntry
        {
            public int? leftLineNum;
            public string leftText;
            public bool isLeftDiff;

            public int? rightLineNum;
            public string rightText;
            public bool isRightDiff;
        }
    }
}