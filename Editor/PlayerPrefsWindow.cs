using System;
using System.Collections.Generic;
using PlayerPrefsEditor.Editor.Providers;
using PlayerPrefsEditor.Editor.Services;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayerPrefsEditor.Editor
{
    public class PlayerPrefsWindow : EditorWindow
    {
        private ListView _listView;
        private List<PrefItem> _allPrefs = new ();
        private readonly List<PrefItem> _filteredPrefs = new ();
        
        private PrefCategory _currentCategory = PrefCategory.Project;
        private string _searchQuery = "";

        private enum SortColumn { Key, Type, Value }
        private SortColumn _currentSortColumn = SortColumn.Key;
        private bool _sortAscending = true;
        
        private readonly HashSet<string> _favorites = new ();
        private Dictionary<SortColumn, Label> _headerLabels;
        private double _lastRefreshTime;
        private bool _autoRefreshEnabled = true;

        private const string FAVORITES_PREFS_KEY = "PlayerPrefsEditor.Favorites";
        private const double AUTO_REFRESH_INTERVAL = 1.0;

        [MenuItem("Tools/Player Prefs Editor")]
        public static void ShowExample()
        {
            PlayerPrefsWindow wnd = GetWindow<PlayerPrefsWindow>();
            wnd.titleContent = new ("Player Prefs Editor");
            wnd.minSize = new (400, 300);
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            
            LoadFavorites();

            VisualElement toolbar = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    paddingBottom = 5,
                    paddingTop = 5,
                    paddingLeft = 5,
                    alignItems = Align.Center
                }
            };
            
            Toolbar categoryToolbar = new ();
            
            ToolbarToggle projectToggle = new ()
            {
                text = "Project", 
                value = true
            };
            
            ToolbarToggle systemToggle = new ()
            {
                text = "System", 
                value = false
            };
            
            projectToggle.RegisterValueChangedCallback(evt => 
            {
                if (evt.newValue) 
                {
                    systemToggle.SetValueWithoutNotify(false);
                    _currentCategory = PrefCategory.Project;
                    ApplyFilters();
                } 
                else if (!systemToggle.value) 
                {
                    projectToggle.SetValueWithoutNotify(true);
                }
            });
            
            systemToggle.RegisterValueChangedCallback(evt => 
            {
                if (evt.newValue) 
                {
                    projectToggle.SetValueWithoutNotify(false);
                    _currentCategory = PrefCategory.System;
                    ApplyFilters();
                } else if (!projectToggle.value) 
                {
                    systemToggle.SetValueWithoutNotify(true);
                }
            });

            categoryToolbar.Add(projectToggle);
            categoryToolbar.Add(systemToggle);
            toolbar.Add(categoryToolbar);

            ToolbarSearchField searchField = new ()
            {
                style =
                {
                    width = 200, 
                    marginLeft = 10
                }
            };
            searchField.RegisterValueChangedCallback(evt => 
            {
                _searchQuery = evt.newValue?.ToLowerInvariant() ?? "";
                ApplyFilters();
            });
            toolbar.Add(searchField);

            Button addKeyBtn = CreateIconButton("", "Toolbar Plus", ShowAddKeyDialog, new Color(0.2f, 0.6f, 0.2f), Color.white, "Add Key");
            addKeyBtn.style.marginLeft = 10;
            toolbar.Add(addKeyBtn);

            Button exportBtn = CreateIconButton("", "Toolbar Plus More", () => ImportExportService.Export(_filteredPrefs), null, null, "Export");
            exportBtn.style.marginLeft = 10;
            toolbar.Add(exportBtn);

            Button importBtn = CreateIconButton("", "FolderOpened Icon", () => ImportExportService.Import(RefreshList), null, null, "Import");
            importBtn.style.marginLeft = 5;
            toolbar.Add(importBtn);

            VisualElement spacer = new ()
            {
                style =
                {
                    flexGrow = 1
                }
            };
            
            toolbar.Add(spacer);

            Button refreshBtn = CreateIconButton("", "Refresh", RefreshList, null, null, "Refresh");
            toolbar.Add(refreshBtn);

            ToolbarToggle autoRefreshToggle = new ()
            {
                tooltip = "Auto Refresh (1s)",
                value = _autoRefreshEnabled,
                style = { marginLeft = 5, marginRight = 5 }
            };
            
            Texture2D autoRefreshIcon = EditorGUIUtility.IconContent("d_preAudioAutoPlayOn")?.image as Texture2D;
            if (autoRefreshIcon != null)
            {
                autoRefreshToggle.Add(new Image { image = autoRefreshIcon, style = { width = 16, height = 16 } });
            }
            else
            {
                autoRefreshToggle.text = "Auto";
            }

            autoRefreshToggle.RegisterValueChangedCallback(evt => 
            {
                _autoRefreshEnabled = evt.newValue;
            });
            toolbar.Add(autoRefreshToggle);

            Button deleteAllBtn = CreateIconButton("", "TreeEditor.Trash", DeleteAll, new Color(0.8f, 0.2f, 0.2f), Color.white, "Delete All");
            deleteAllBtn.style.marginLeft = 10;
            toolbar.Add(deleteAllBtn);

            root.Add(toolbar);

            VisualElement infoBar = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    paddingBottom = 4,
                    paddingTop = 4,
                    paddingLeft = 8,
                    paddingRight = 8,
                    backgroundColor = new Color(0, 0, 0, 0.1f),
                    borderBottomWidth = 1,
                    borderBottomColor = Color.gray,
                    alignItems = Align.Center
                }
            };
            
            string osIconName = PlayerPrefsProvider.GetPlatformIconName();
            
            Texture2D osIconTex = EditorGUIUtility.IconContent(osIconName)?.image as Texture2D;
            
            if (osIconTex != null)
            {
                Image osIcon = new ()
                {
                    image = osIconTex, style =
                    {
                        width = 16, 
                        height = 16, 
                        marginRight = 6
                    }
                };
                
                infoBar.Add(osIcon);
            }
            
            Label pathLabel = new (PlayerPrefsProvider.GetStoragePath())
            {
                style = 
                { 
                    unityFontStyleAndWeight = FontStyle.Italic, 
                    color = new Color(0.6f, 0.6f, 0.6f) 
                }
            };
            
            infoBar.Add(pathLabel);
            
            root.Add(infoBar);

            VisualElement header = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    paddingBottom = 5,
                    paddingTop = 5,
                    paddingLeft = 5,
                    borderBottomWidth = 1,
                    borderBottomColor = Color.gray
                }
            };
            
            Label keyHeader = new ("Key") 
            { 
                style = 
                { 
                    width = Length.Percent(45), 
                    unityFontStyleAndWeight = FontStyle.Bold,
                    paddingLeft = Length.Percent(5)
                } 
            };
            
            Label typeHeader = new ("Type") 
            { 
                style = 
                { 
                    width = Length.Percent(10), 
                    unityFontStyleAndWeight = FontStyle.Bold, 
                    paddingLeft = 5
                } 
            };
            
            Label valueHeader = new ("Value") 
            { 
                style = 
                { 
                    width = Length.Percent(35), 
                    unityFontStyleAndWeight = FontStyle.Bold, 
                    paddingLeft = 10
                } 
            };
            
            keyHeader.RegisterCallback<MouseDownEvent>(e => OnHeaderClicked(SortColumn.Key));
            typeHeader.RegisterCallback<MouseDownEvent>(e => OnHeaderClicked(SortColumn.Type));
            valueHeader.RegisterCallback<MouseDownEvent>(e => OnHeaderClicked(SortColumn.Value));

            _headerLabels = new() 
            {
                { SortColumn.Key, keyHeader },
                { SortColumn.Type, typeHeader },
                { SortColumn.Value, valueHeader }
            };

            header.Add(keyHeader);
            header.Add(typeHeader);
            header.Add(valueHeader);
            
            header.Add(new Label("") 
            { 
                style = 
                { 
                    width = Length.Percent(10) 
                } 
            });
            
            root.Add(header);
            
            UpdateHeaderUI();

            _listView = new ()
            {
                style =
                {
                    flexGrow = 1
                },
                makeItem = MakeListItem,
                bindItem = BindListItem,
                itemsSource = _filteredPrefs,
                selectionType = SelectionType.Single,
                fixedItemHeight = 28
            };

            root.Add(_listView);

            RefreshList();
        }

        private void OnEnable()
        {
            EditorApplication.update += OnEditorUpdate;
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
        }

        private void OnEditorUpdate()
        {
            if (!_autoRefreshEnabled || !Application.isPlaying)
            {
                return;
            }

            if (EditorApplication.timeSinceStartup - _lastRefreshTime > AUTO_REFRESH_INTERVAL)
            {
                _lastRefreshTime = EditorApplication.timeSinceStartup;
                CheckForChangesAndRefresh();
            }
        }

        private void CheckForChangesAndRefresh()
        {
            List<PrefItem> currentPrefs = PlayerPrefsProvider.GetAllPrefs();
            
            bool hasChanges = false;

            if (currentPrefs.Count != _allPrefs.Count)
            {
                hasChanges = true;
            }
            else
            {
                Dictionary<string, string> oldPrefsDict = new ();
                
                foreach (PrefItem pref in _allPrefs)
                {
                    oldPrefsDict[pref.key] = pref.value;
                }

                foreach (PrefItem pref in currentPrefs)
                {
                    if (!oldPrefsDict.TryGetValue(pref.key, out string oldValue) || oldValue != pref.value)
                    {
                        hasChanges = true;
                        break;
                    }
                }
            }

            if (hasChanges)
            {
                _allPrefs = currentPrefs;
                
                ApplyFilters();
                Repaint(); 
            }
        }

        private void ApplyFilters()
        {
            _filteredPrefs.Clear();
            
            foreach (PrefItem pref in _allPrefs)
            {
                bool categoryMatch = pref.category == _currentCategory;
                bool searchMatch = string.IsNullOrEmpty(_searchQuery) || 
                                   pref.key.ToLowerInvariant().Contains(_searchQuery) || 
                                   pref.value.ToLowerInvariant().Contains(_searchQuery);

                if (categoryMatch && searchMatch)
                {
                    _filteredPrefs.Add(pref);
                }
            }
            
            _filteredPrefs.Sort((a, b) => 
            {
                bool aFav = _favorites.Contains(a.key);
                bool bFav = _favorites.Contains(b.key);
                
                if (aFav != bFav)
                {
                    return aFav ? -1 : 1;
                }

                int result = 0;
                
                switch (_currentSortColumn)
                {
                    case SortColumn.Key: 
                        result = string.Compare(a.key, b.key, StringComparison.OrdinalIgnoreCase); 
                        break;
                    case SortColumn.Type: 
                        result = a.type.CompareTo(b.type); 
                        break;
                    case SortColumn.Value: 
                        result = string.Compare(a.value, b.value, StringComparison.OrdinalIgnoreCase); 
                        break;
                }
                
                return _sortAscending ? result : -result;
            });
            
            _listView.Rebuild();
        }

        private void RefreshList()
        {
            _allPrefs = PlayerPrefsProvider.GetAllPrefs();
            ApplyFilters();
        }

        private void DeleteAll()
        {
            if (EditorUtility.DisplayDialog("Delete All PlayerPrefs", "Are you sure you want to delete ALL PlayerPrefs? This action cannot be undone.", "Yes, Delete All", "Cancel"))
            {
                PlayerPrefs.DeleteAll();
                PlayerPrefs.Save();
                RefreshList();
            }
        }

        private void ShowAddKeyDialog()
        {
            AddKeyWindow.ShowDialog(this);
        }

        public void AddNewKey(string key, PrefType type, string value)
        {
            if (PlayerPrefs.HasKey(key))
            {
                if (!EditorUtility.DisplayDialog("key Exists", $"The key '{key}' already exists. Do you want to overwrite it?", "Yes", "No"))
                {
                    return;
                }
            }

            switch (type)
            {
                case PrefType.Int:
                    if (int.TryParse(value, out int intVal))
                    {
                        PlayerPrefs.SetInt(key, intVal);
                    }
                    else
                    {
                        Debug.LogError("Invalid Int value"); 
                        return;
                    }
                    break;
                case PrefType.Float:
                    if (float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float floatVal))
                    {
                        PlayerPrefs.SetFloat(key, floatVal);
                    }
                    else
                    {
                        Debug.LogError("Invalid Float value"); 
                        return;
                    }
                    break;
                case PrefType.String:
                    PlayerPrefs.SetString(key, value);
                    break;
            }

            PlayerPrefs.Save();
            RefreshList();
        }

        private VisualElement MakeListItem()
        {
            VisualElement row = new ()
            {
                style =
                {
                    flexDirection = FlexDirection.Row, 
                    alignItems = Align.Stretch, 
                    paddingLeft = 5, 
                    borderBottomWidth = 1, 
                    borderBottomColor = new Color(0.5f, 0.5f, 0.5f, 0.2f)
                }
            };
            
            Button favBtn = new ()
            {
                name = "favBtn",
                style =
                {
                    width = Length.Percent(5),
                    backgroundColor = Color.clear,
                    borderBottomWidth = 0,
                    borderTopWidth = 0,
                    borderLeftWidth = 0,
                    borderRightWidth = 0,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    fontSize = 14,
                    paddingLeft = 0,
                    paddingRight = 0,
                    paddingTop = 0,
                    paddingBottom = 0
                }
            };
            
            Label keyLabel = new ()
            {
                name = "key", style =
                {
                    width = Length.Percent(40), 
                    overflow = Overflow.Hidden, 
                    unityTextAlign = TextAnchor.MiddleLeft,
                    borderRightWidth = 1,
                    borderRightColor = Color.gray,
                    paddingRight = 5
                }
            };
            
            Label typeLabel = new ()
            {
                name = "type", style =
                {
                    width = Length.Percent(10), 
                    borderRightWidth = 1, 
                    borderRightColor = Color.gray, 
                    paddingLeft = 5, 
                    unityTextAlign = TextAnchor.MiddleLeft
                }
            };
            
            VisualElement valueContainer = new ()
            {
                name = "valueContainer", 
                style =
                {
                    width = Length.Percent(35), 
                    flexDirection = FlexDirection.Row, 
                    paddingLeft = 10, 
                    alignItems = Align.Center
                }
            };
            
            Label valueLabel = new ()
            {
                name = "valueLabel", 
                style =
                {
                    flexGrow = 1, 
                    overflow = Overflow.Hidden
                }
            };
            
            TextField valueField = new ()
            {
                name = "valueField", 
                style =
                {
                    flexGrow = 1, 
                    display = DisplayStyle.None
                }
            };
            
            valueContainer.Add(valueLabel);
            valueContainer.Add(valueField);

            VisualElement actionsContainer = new ()
            {
                style =
                {
                    width = Length.Percent(10), 
                    flexDirection = FlexDirection.Row, 
                    justifyContent = Justify.FlexEnd, 
                    paddingRight = 5, 
                    alignItems = Align.Center
                }
            };
            
            Button jsonBtn = CreateIconButton("", "d_TextAsset Icon", null, new Color(0.2f, 0.4f, 0.6f), Color.white);
            jsonBtn.name = "jsonBtn";
            jsonBtn.style.width = 25; 
            jsonBtn.style.height = 20; 
            jsonBtn.style.display = DisplayStyle.None;
            jsonBtn.clicked += () => 
            {
                if (jsonBtn.userData is PrefItem prefItem)
                {
                    JsonViewerWindow.ShowDialog(prefItem.key, prefItem.value, (newJson) => 
                    {
                        PlayerPrefs.SetString(prefItem.key, newJson);
                        PlayerPrefs.Save();
                        prefItem.value = newJson;
                        RefreshList();
                    });
                }
            };
            
            Button deleteBtn = CreateIconButton("", "TreeEditor.Trash", null);
            deleteBtn.name = "deleteBtn";
            deleteBtn.style.width = 25; 
            deleteBtn.style.height = 20; 
            deleteBtn.style.marginLeft = 5;
            Image delImg = deleteBtn.Q<Image>();
            
            if (delImg != null)
            {
                delImg.tintColor = new (1f, 1f, 1f);
            }
            
            deleteBtn.clicked += () => 
            {
                string key = deleteBtn.userData as string;
                
                if (!string.IsNullOrEmpty(key))
                {
                    if (EditorUtility.DisplayDialog("Delete key", $"Are you sure you want to delete the key '{key}'?", "Yes", "Cancel"))
                    {
                        PlayerPrefs.DeleteKey(key);
                        PlayerPrefs.Save();
                        RefreshList();
                    }
                }
            };

            actionsContainer.Add(jsonBtn);
            actionsContainer.Add(deleteBtn);

            row.Add(favBtn);
            row.Add(keyLabel);
            row.Add(typeLabel);
            row.Add(valueContainer);
            row.Add(actionsContainer);

            row.RegisterCallback<MouseDownEvent>(evt => {
                
                if (evt.clickCount == 2)
                {
                    StartEditing(row);
                }
            });

            return row;
        }

        private void BindListItem(VisualElement e, int i)
        {
            if (i < 0 || i >= _filteredPrefs.Count)
            {
                return;
            }

            PrefItem item = _filteredPrefs[i];
            
            e.userData = i;
            
            Button favBtn = e.Q<Button>("favBtn");
            bool isFav = _favorites.Contains(item.key);
            favBtn.text = isFav ? "★" : "☆";
            favBtn.style.color = isFav ? new (1f, 0.8f, 0.2f) : Color.gray;
            
            favBtn.userData = item.key;
            
            favBtn.UnregisterCallback<ClickEvent>(OnFavBtnClicked);
            favBtn.RegisterCallback<ClickEvent>(OnFavBtnClicked);
            
            e.Q<Label>("key").text = item.key;
            
            Label typeLabel = e.Q<Label>("type");
            typeLabel.text = item.type.ToString();
            
            switch (item.type)
            {
                case PrefType.Int: typeLabel.style.color = new Color(0.4f, 0.8f, 1f); 
                    break;
                case PrefType.Float: typeLabel.style.color = new Color(0.6f, 1f, 0.6f); 
                    break;
                case PrefType.String: typeLabel.style.color = new Color(1f, 0.8f, 0.4f); 
                    break;
            }

            Label valueLabel = e.Q<Label>("valueLabel");
            TextField valueField = e.Q<TextField>("valueField");
            
            valueLabel.text = item.value;
            valueLabel.style.display = DisplayStyle.Flex;
            valueField.style.display = DisplayStyle.None;
            
            valueField.UnregisterCallback<FocusOutEvent>(OnEditFocusOut);
            valueField.UnregisterCallback<KeyDownEvent>(OnEditKeyDown);

            Button deleteBtn = e.Q<Button>("deleteBtn");
            deleteBtn.userData = item.key;

            Button jsonBtn = e.Q<Button>("jsonBtn");
            
            if (item.type == PrefType.String && IsJson(item.value))
            {
                jsonBtn.style.display = DisplayStyle.Flex;
                jsonBtn.userData = item;
            }
            else
            {
                jsonBtn.style.display = DisplayStyle.None;
            }
        }


        private void OnFavBtnClicked(ClickEvent evt)
        {
            if (evt.currentTarget is Button btn)
            {
                string key = btn.userData as string;
                
                if (!string.IsNullOrEmpty(key))
                {
                    if (_favorites.Contains(key))
                    {
                        _favorites.Remove(key);
                    }
                    else
                    {
                        _favorites.Add(key);
                    }
                    
                    SaveFavorites();
                    ApplyFilters();
                }
            }
        }

        private static bool IsJson(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return false;
            }
            
            str = str.Trim();
            
            return str.StartsWith("{") && str.EndsWith("}") || str.StartsWith("[") && str.EndsWith("]");
        }

        private void StartEditing(VisualElement row)
        {
            int index = (int)row.userData;
            
            if (index < 0 || index >= _filteredPrefs.Count)
            {
                return;
            }
            
            PrefItem item = _filteredPrefs[index];
            Label valueLabel = row.Q<Label>("valueLabel");
            TextField valueField = row.Q<TextField>("valueField");

            valueLabel.style.display = DisplayStyle.None;
            valueField.style.display = DisplayStyle.Flex;
            
            valueField.value = item.value;
            valueField.userData = row;
            
            valueField.RegisterCallback<FocusOutEvent>(OnEditFocusOut);
            valueField.RegisterCallback<KeyDownEvent>(OnEditKeyDown);

            valueField.schedule
                .Execute(() =>
                {
                    valueField.Focus();
                    valueField.SelectAll();
                })
                .StartingIn(10);
        }

        private void OnEditFocusOut(FocusOutEvent evt)
        {
            if (evt.currentTarget is TextField field)
            {
                FinishEditing(field);
            }
        }

        private void OnEditKeyDown(KeyDownEvent evt)
        {
            if (evt.currentTarget is TextField field)
            {
                switch (evt.keyCode)
                {
                    case KeyCode.Return or KeyCode.KeypadEnter: FinishEditing(field); 
                        break;
                    case KeyCode.Escape: CancelEditing(field); 
                        break;
                }
            }
        }

        private void FinishEditing(TextField field)
        {
            if (field.userData is not VisualElement row)
            {
                return;
            }

            int index = (int)row.userData;
            
            if (index < 0 || index >= _filteredPrefs.Count)
            {
                return;
            }

            PrefItem item = _filteredPrefs[index];
            string newValue = field.value;
            bool saved = false;

            switch (item.type)
            {
                case PrefType.Int:
                    if (int.TryParse(newValue, out int intVal))
                    {
                        PlayerPrefs.SetInt(item.key, intVal);
                        item.value = intVal.ToString();
                        saved = true;
                    }
                    else
                    {
                        Debug.LogWarning($"Cannot parse '{newValue}' as Int.");
                    }
                    break;
                case PrefType.Float:
                    if (float.TryParse(newValue, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float floatVal))
                    {
                        PlayerPrefs.SetFloat(item.key, floatVal);
                        item.value = floatVal.ToString("G", System.Globalization.CultureInfo.InvariantCulture);
                        saved = true;
                    }
                    else
                    {
                        Debug.LogWarning($"Cannot parse '{newValue}' as Float.");
                    }
                    break;
                case PrefType.String:
                    PlayerPrefs.SetString(item.key, newValue);
                    item.value = newValue;
                    saved = true;
                    break;
            }

            if (saved)
            {
                PlayerPrefs.Save();
            }

            CancelEditing(field);
        }

        private void CancelEditing(TextField field)
        {
            if (field.userData is not VisualElement row)
            {
                return;
            }

            int index = (int)row.userData;
            
            if (index >= 0 && index < _filteredPrefs.Count)
            {
                PrefItem item = _filteredPrefs[index];
                Label valueLabel = row.Q<Label>("valueLabel");
                
                valueLabel.text = item.value;
                valueLabel.style.display = DisplayStyle.Flex;
                field.style.display = DisplayStyle.None;
                
                field.UnregisterCallback<FocusOutEvent>(OnEditFocusOut);
                field.UnregisterCallback<KeyDownEvent>(OnEditKeyDown);
            }
        }

        private void OnHeaderClicked(SortColumn column)
        {
            if (_currentSortColumn == column)
            {
                _sortAscending = !_sortAscending;
            }
            else
            {
                _currentSortColumn = column;
                _sortAscending = true;
            }
            UpdateHeaderUI();
            ApplyFilters();
        }

        private void UpdateHeaderUI()
        {
            if (_headerLabels == null)
            {
                return;
            }

            foreach (KeyValuePair<SortColumn, Label> kvp in _headerLabels)
            {
                string baseText = kvp.Key.ToString();
                
                if (kvp.Key == _currentSortColumn)
                {
                    kvp.Value.text = baseText + (_sortAscending ? " ▲" : " ▼");
                }
                else
                {
                    kvp.Value.text = baseText;
                }
            }
        }

        private void LoadFavorites()
        {
            _favorites.Clear();
            
            string favorites = EditorPrefs.GetString(FAVORITES_PREFS_KEY, "");
            
            if (!string.IsNullOrEmpty(favorites))
            {
                foreach (string item in favorites.Split('|'))
                {
                    _favorites.Add(item);
                }
            }
        }

        private void SaveFavorites()
        {
            EditorPrefs.SetString(FAVORITES_PREFS_KEY, string.Join("|", _favorites));
        }

        private static Button CreateIconButton(string text, string iconName, Action onClick = null, Color? bgColor = null, Color? textColor = null, string tooltip = null)
        {
            Button btn = new (onClick)
            {
                tooltip = tooltip,
                style =
                {
                    flexDirection = FlexDirection.Row, 
                    alignItems = Align.Center, 
                    justifyContent = Justify.Center, 
                    paddingLeft = 4, 
                    paddingRight = 4, 
                    paddingTop = 4, 
                    paddingBottom = 4,
                    width = string.IsNullOrEmpty(text) ? 28 : StyleKeyword.Null,
                    height = 24
                }
            };

            if (bgColor.HasValue)
            {
                btn.style.backgroundColor = bgColor.Value;
            }
            
            if (!string.IsNullOrEmpty(iconName))
            {
                Texture2D icon = EditorGUIUtility.IconContent(iconName)?.image as Texture2D;
                
                if (icon != null)
                {
                    Image img = new ()
                    {
                        image = icon,
                        style =
                        {
                            width = 16, 
                            height = 16, 
                            marginRight = string.IsNullOrEmpty(text) ? 0 : 4
                        }
                    };
                    
                    if (textColor.HasValue)
                    {
                        img.tintColor = textColor.Value;
                    }
                    
                    btn.Add(img);
                }
            }
            
            if (!string.IsNullOrEmpty(text))
            {
                Label lbl = new (text)
                {
                    style =
                    {
                        paddingLeft = 0, 
                        paddingRight = 0, 
                        paddingTop = 0, 
                        paddingBottom = 0
                    }
                };
                
                if (textColor.HasValue)
                {
                    lbl.style.color = textColor.Value;
                    lbl.style.unityFontStyleAndWeight = FontStyle.Bold;
                }
                
                btn.Add(lbl);
            }
            
            return btn;
        }
    }
}