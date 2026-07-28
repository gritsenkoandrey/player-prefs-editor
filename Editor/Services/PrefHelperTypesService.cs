using System;
using System.Text.RegularExpressions;
using PlayerPrefsEditor.Editor.Providers;
using UnityEngine;

namespace PlayerPrefsEditor.Editor.Services
{
    public static class PrefHelperTypesService
    {
        public static bool IsBool(PrefItem item, out bool boolValue)
        {
            boolValue = false;

            if (item == null)
            {
                return false;
            }

            if (item.type == PrefType.Int)
            {
                if (item.value == "0")
                {
                    boolValue = false;

                    return true;
                }

                if (item.value == "1")
                {
                    boolValue = true;

                    return true;
                }
            }
            else if (item.type == PrefType.String)
            {
                if (string.Equals(item.value, "true", StringComparison.OrdinalIgnoreCase))
                {
                    boolValue = true;

                    return true;
                }

                if (string.Equals(item.value, "false", StringComparison.OrdinalIgnoreCase))
                {
                    boolValue = false;

                    return true;
                }
            }

            return false;
        }

        public static void ToggleBool(PrefItem item)
        {
            if (item == null)
            {
                return;
            }

            if (item.type == PrefType.Int)
            {
                int current = item.value == "1" ? 0 : 1;
                PlayerPrefs.SetInt(item.key, current);
                item.value = current.ToString();
            }
            else if (item.type == PrefType.String)
            {
                bool current = string.Equals(item.value, "true", StringComparison.OrdinalIgnoreCase);
                string newStr = (!current).ToString().ToLowerInvariant();
                PlayerPrefs.SetString(item.key, newStr);
                item.value = newStr;
            }

            PlayerPrefs.Save();
        }

        public static bool IsColor(string str, out Color color)
        {
            color = Color.clear;

            if (string.IsNullOrWhiteSpace(str))
            {
                return false;
            }

            str = str.Trim();

            if (!str.StartsWith("#") && !str.StartsWith("RGBA", StringComparison.OrdinalIgnoreCase))
            {
                if (str.Length is 6 or 8 && IsHexString(str))
                {
                    str = "#" + str;
                }
                else
                {
                    return false;
                }
            }

            return ColorUtility.TryParseHtmlString(str, out color);
        }

        private static bool IsHexString(string str)
        {
            foreach (char c in str)
            {
                bool isHexDigit = c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F';

                if (!isHexDigit)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsVector(string str, out string vectorSummary)
        {
            vectorSummary = null;

            if (string.IsNullOrWhiteSpace(str))
            {
                return false;
            }

            str = str.Trim();

            string clean = str.Trim('(', ')', '[', ']');
            string[] parts = clean.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length is >= 2 and <= 4)
            {
                bool allFloats = true;

                foreach (string p in parts)
                {
                    if (!float.TryParse(p, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _))
                    {
                        allFloats = false;

                        break;
                    }
                }

                if (allFloats)
                {
                    vectorSummary = $"Vec{parts.Length}({string.Join(", ", parts)})";

                    return true;
                }
            }

            return false;
        }

        public static bool IsBase64(string str, out string decodedText)
        {
            decodedText = null;

            if (string.IsNullOrWhiteSpace(str) || str.Length < 8)
            {
                return false;
            }

            str = str.Trim();

            if (str.Length % 4 != 0)
            {
                return false;
            }

            if (!Regex.IsMatch(str, @"^[a-zA-Z0-9\+/=]+$"))
            {
                return false;
            }

            try
            {
                byte[] bytes = Convert.FromBase64String(str);
                string decoded = System.Text.Encoding.UTF8.GetString(bytes);

                int printableChars = 0;

                foreach (char c in decoded)
                {
                    if (!char.IsControl(c) || c == '\r' || c == '\n' || c == '\t')
                    {
                        printableChars++;
                    }
                }

                if (printableChars > 0 && (float)printableChars / decoded.Length > 0.85f)
                {
                    decodedText = decoded;

                    return true;
                }
            }
            catch
            {
                // Not valid base64
            }

            return false;
        }
    }
}
