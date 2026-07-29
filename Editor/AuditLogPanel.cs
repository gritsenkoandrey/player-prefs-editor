using System.Collections.Generic;
using PlayerPrefsEditor.Editor.Services;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayerPrefsEditor.Editor
{
    public sealed class AuditLogPanel : VisualElement
    {
        private readonly ScrollView _scrollView;
        private readonly Label _titleLabel;
        private string _searchFilter = "";

        private bool _isResizing;
        private float _startMouseY;
        private float _startHeight;
        private const float MIN_PANEL_HEIGHT = 80f;
        private const float MAX_PANEL_HEIGHT = 450f;

        public AuditLogPanel()
        {
            style.flexDirection = FlexDirection.Column;
            style.height = 160;
            style.minHeight = MIN_PANEL_HEIGHT;
            style.flexShrink = 0;
            style.backgroundColor = new Color(0.12f, 0.12f, 0.12f);
            style.borderTopWidth = 1;
            style.borderTopColor = Color.gray;
            style.paddingTop = 0;
            style.paddingBottom = 4;
            style.paddingLeft = 8;
            style.paddingRight = 8;

            VisualElement splitter = new ()
            {
                tooltip = "Drag to resize Audit Log panel height",
                style =
                {
                    height = 6,
                    backgroundColor = new Color(0.2f, 0.2f, 0.2f),
                    marginBottom = 4,
                    marginTop = 0
                }
            };

            splitter.RegisterCallback<MouseEnterEvent>(_ =>
            {
                splitter.style.backgroundColor = new Color(0.35f, 0.6f, 0.9f);
            });

            splitter.RegisterCallback<MouseLeaveEvent>(_ =>
            {
                if (!_isResizing)
                {
                    splitter.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f);
                }
            });

            splitter.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.button == 0)
                {
                    _isResizing = true;
                    _startMouseY = e.mousePosition.y;
                    _startHeight = resolvedStyle.height > 0 ? resolvedStyle.height : style.height.value.value;
                    splitter.CaptureMouse();
                    e.StopPropagation();
                }
            });

            splitter.RegisterCallback<MouseMoveEvent>(e =>
            {
                if (_isResizing)
                {
                    float deltaY = _startMouseY - e.mousePosition.y;
                    float newHeight = Mathf.Clamp(_startHeight + deltaY, MIN_PANEL_HEIGHT, MAX_PANEL_HEIGHT);
                    style.height = newHeight;
                    e.StopPropagation();
                }
            });

            splitter.RegisterCallback<MouseUpEvent>(e =>
            {
                if (_isResizing)
                {
                    _isResizing = false;
                    splitter.ReleaseMouse();
                    splitter.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f);
                    e.StopPropagation();
                }
            });

            Add(splitter);

            VisualElement header = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    marginBottom = 4,
                    paddingBottom = 2,
                    borderBottomWidth = 1,
                    borderBottomColor = new Color(0.3f, 0.3f, 0.3f)
                }
            };

            _titleLabel = new ("Audit Log (0 entries)")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    fontSize = 11,
                    color = new Color(0.9f, 0.9f, 0.9f)
                }
            };
            header.Add(_titleLabel);

            VisualElement spacer = new () { style = { flexGrow = 1 } };
            header.Add(spacer);

            ToolbarSearchField searchField = new ()
            {
                style = { width = 160, marginRight = 8 }
            };
            searchField.RegisterValueChangedCallback(evt =>
            {
                _searchFilter = evt.newValue?.ToLowerInvariant() ?? "";
                RefreshLogs();
            });
            header.Add(searchField);

            Button clearBtn = new (AuditLogService.ClearLog)
            {
                text = "Clear Log",
                style =
                {
                    height = 20,
                    fontSize = 10,
                    paddingLeft = 6,
                    paddingRight = 6
                }
            };
            header.Add(clearBtn);

            Add(header);

            _scrollView = new ()
            {
                style =
                {
                    flexGrow = 1
                }
            };
            Add(_scrollView);

            AuditLogService.OnLogUpdated += OnLogUpdated;
            RefreshLogs();
        }

        public void DetachEvents()
        {
            AuditLogService.OnLogUpdated -= OnLogUpdated;
        }

        private void OnLogUpdated()
        {
            RefreshLogs();
        }

        private void RefreshLogs()
        {
            _scrollView.Clear();

            IReadOnlyList<PrefChangeEvent> logs = AuditLogService.LogEntries;
            _titleLabel.text = $"Audit Log ({logs.Count} entries)";

            if (logs.Count == 0)
            {
                Label emptyLabel = new ("No changes recorded yet. Enable Auto-Refresh or edit PlayerPrefs to see live audit logs.")
                {
                    style =
                    {
                        color = Color.gray,
                        unityFontStyleAndWeight = FontStyle.Italic,
                        marginTop = 10,
                        unityTextAlign = TextAnchor.MiddleCenter
                    }
                };
                _scrollView.Add(emptyLabel);

                return;
            }

            foreach (PrefChangeEvent entry in logs)
            {
                if (!string.IsNullOrEmpty(_searchFilter))
                {
                    bool matchKey = entry.key.ToLowerInvariant().Contains(_searchFilter);
                    bool matchOld = entry.oldValue != null && entry.oldValue.ToLowerInvariant().Contains(_searchFilter);
                    bool matchNew = entry.newValue != null && entry.newValue.ToLowerInvariant().Contains(_searchFilter);

                    if (!matchKey && !matchOld && !matchNew)
                    {
                        continue;
                    }
                }

                VisualElement row = new ()
                {
                    style =
                    {
                        flexDirection = FlexDirection.Row,
                        alignItems = Align.Center,
                        paddingTop = 2,
                        paddingBottom = 2,
                        borderBottomWidth = 1,
                        borderBottomColor = new Color(0.25f, 0.25f, 0.25f, 0.4f)
                    }
                };

                Label timeLabel = new ($"[{entry.timestamp:HH:mm:ss}]")
                {
                    style =
                    {
                        color = new Color(0.6f, 0.6f, 0.6f),
                        fontSize = 10,
                        marginRight = 6
                    }
                };
                row.Add(timeLabel);

                Label tagLabel = new ()
                {
                    style =
                    {
                        fontSize = 10,
                        unityFontStyleAndWeight = FontStyle.Bold,
                        marginRight = 6,
                        paddingLeft = 4,
                        paddingRight = 4,
                        borderTopLeftRadius = 2,
                        borderTopRightRadius = 2,
                        borderBottomLeftRadius = 2,
                        borderBottomRightRadius = 2
                    }
                };

                switch (entry.changeType)
                {
                    case PrefChangeType.Added:
                        tagLabel.text = "ADDED";
                        tagLabel.style.backgroundColor = new Color(0.2f, 0.6f, 0.2f, 0.4f);
                        tagLabel.style.color = new Color(0.4f, 1f, 0.4f);
                        break;
                    case PrefChangeType.Modified:
                        tagLabel.text = "MODIFIED";
                        tagLabel.style.backgroundColor = new Color(0.7f, 0.5f, 0.1f, 0.4f);
                        tagLabel.style.color = new Color(1f, 0.8f, 0.3f);
                        break;
                    case PrefChangeType.Deleted:
                        tagLabel.text = "DELETED";
                        tagLabel.style.backgroundColor = new Color(0.7f, 0.2f, 0.2f, 0.4f);
                        tagLabel.style.color = new Color(1f, 0.4f, 0.4f);
                        break;
                }
                row.Add(tagLabel);

                Label keyLabel = new (entry.key)
                {
                    style =
                    {
                        unityFontStyleAndWeight = FontStyle.Bold,
                        fontSize = 11,
                        marginRight = 8,
                        color = Color.white
                    }
                };
                row.Add(keyLabel);

                string valDiffText = "";

                switch (entry.changeType)
                {
                    case PrefChangeType.Added:
                        valDiffText = $"= \"{Truncate(entry.newValue, 40)}\"";
                        break;
                    case PrefChangeType.Modified:
                        valDiffText = $"\"{Truncate(entry.oldValue, 25)}\" ➔ \"{Truncate(entry.newValue, 25)}\"";
                        break;
                    case PrefChangeType.Deleted:
                        valDiffText = $"(was \"{Truncate(entry.oldValue, 40)}\")";
                        break;
                }

                Label valLabel = new (valDiffText)
                {
                    style =
                    {
                        fontSize = 10,
                        color = new Color(0.8f, 0.8f, 0.8f)
                    }
                };
                row.Add(valLabel);

                _scrollView.Add(row);
            }
        }

        private static string Truncate(string value, int maxLen)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }

            if (value.Length <= maxLen)
            {
                return value;
            }

            return value.Substring(0, maxLen) + "...";
        }
    }
}
