using System.Collections.Generic;
using PlayerPrefsEditor.Editor.Providers;
using PlayerPrefsEditor.Editor.Services;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayerPrefsEditor.Editor
{
    public sealed class PrefsInfoPanel : VisualElement
    {
        private readonly Label _countLabel;
        private readonly Label _typesLabel;
        private readonly Label _sizeLabel;
        private readonly Label _pathLabel;

        public PrefsInfoPanel()
        {
            style.flexDirection = FlexDirection.Row;
            style.flexShrink = 0;
            style.minHeight = 26;
            style.paddingBottom = 4;
            style.paddingTop = 4;
            style.paddingLeft = 8;
            style.paddingRight = 8;
            style.backgroundColor = new Color(0, 0, 0, 0.15f);
            style.borderBottomWidth = 1;
            style.borderBottomColor = Color.gray;
            style.alignItems = Align.Center;

            string osIconName = PlayerPrefsProvider.GetPlatformIconName();
            Texture2D osIconTex = EditorGUIUtility.IconContent(osIconName)?.image as Texture2D;

            if (osIconTex != null)
            {
                Image osIcon = new ()
                {
                    image = osIconTex,
                    tooltip = "Storage Location",
                    style =
                    {
                        width = 16,
                        height = 16,
                        marginRight = 6
                    }
                };
                Add(osIcon);
            }

            _pathLabel = new (PlayerPrefsProvider.GetStoragePath())
            {
                tooltip = PlayerPrefsProvider.GetStoragePath(),
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Italic,
                    color = new Color(0.6f, 0.6f, 0.6f),
                    marginRight = 12,
                    maxWidth = 220,
                    overflow = Overflow.Hidden
                }
            };
            Add(_pathLabel);

            VisualElement spacer = new ()
            {
                style = { flexGrow = 1 }
            };
            Add(spacer);

            _countLabel = new ()
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    fontSize = 11,
                    color = new Color(0.85f, 0.85f, 0.85f),
                    marginRight = 10
                }
            };

            _typesLabel = new ()
            {
                style =
                {
                    fontSize = 11,
                    color = new Color(0.7f, 0.7f, 0.7f),
                    marginRight = 10
                }
            };

            _sizeLabel = new ()
            {
                style =
                {
                    fontSize = 11,
                    color = new Color(0.4f, 0.8f, 1f),
                    unityFontStyleAndWeight = FontStyle.Bold
                }
            };

            Add(_countLabel);
            Add(_typesLabel);
            Add(_sizeLabel);
        }

        public void UpdateStats(List<PrefItem> allPrefs, List<PrefItem> filteredPrefs)
        {
            PrefsStats totalStats = PrefsStatsService.CalculateStats(allPrefs);
            PrefsStats filteredStats = PrefsStatsService.CalculateStats(filteredPrefs);

            if (filteredPrefs != null && allPrefs != null && filteredPrefs.Count != allPrefs.Count)
            {
                _countLabel.text = $"Keys: {filteredStats.totalCount}/{totalStats.totalCount} (Proj: {totalStats.projectCount} | Sys: {totalStats.systemCount})";
            }
            else
            {
                _countLabel.text = $"Keys: {totalStats.totalCount} (Proj: {totalStats.projectCount} | Sys: {totalStats.systemCount})";
            }

            _typesLabel.text = $"[Int: {filteredStats.intCount} | Float: {filteredStats.floatCount} | Str: {filteredStats.stringCount} | JSON: {filteredStats.jsonCount}]";
            _sizeLabel.text = $"Size: ~{filteredStats.GetFormattedSize()}";
        }
    }
}
