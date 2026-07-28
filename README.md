# Advanced PlayerPrefs Editor for Unity

A powerful, fast, and modern UI Toolkit based PlayerPrefs editor and JSON utility for Unity.

Designed to handle thousands of keys efficiently with zero editor lag, **Advanced PlayerPrefs Editor** offers a feature-complete solution to view, edit, debug, profile, and manage your game's `PlayerPrefs` directly within the Unity Editor.

---

## 🌟 Features

*   **⚡️ Modern UI Toolkit Interface:** Virtualized `ListView` rendering ensures smooth 60+ FPS performance even with thousands of keys.
*   **💻 Native Cross-Platform Parsing:** Reads PlayerPrefs natively on **Windows** (Registry) and **macOS** (`.plist` files).
*   **🗂 Project vs. System Separation:** Automatically filters out Unity's internal system keys (e.g. `unity.cloud_userid`, `unitygraphicsquality`), keeping your project's save data clean and focused.
*   **✏️ Inline Live Editing:** Double-click any value to edit it inline with real-time type validation for `Int`, `Float`, and `String`.
*   **📸 Save States & Profiles:** Save complete snapshots of your PlayerPrefs states (e.g. *"Tutorial Completed"*, *"Level 50"*, *"Empty Save"*) to `UserSettings/PlayerPrefsProfiles/`. Restore them in 1-click with **Replace All** or **Merge** modes.
*   **📊 Real-time Statistics & Info Panel:** Displays active key counters (Filtered/Total, Project/System), type breakdown (`Int`, `Float`, `String`, `JSON`), storage location path, and estimated memory footprint (`Bytes` / `KB` / `MB`).
*   **🧩 Smart Helper Types (Bools, Colors, Vectors, Base64):**
    *   **Bools:** 1-click `☑ True` / `☐ False` toggle for `Int` (`0/1`) and `String` (`true/false`) keys.
    *   **Colors:** Live color swatch preview for Hex (`#FF0000`, `FF0000FF`) color strings.
    *   **Vectors:** `Vec2` / `Vec3` / `Vec4` badges for coordinate strings.
    *   **Base64 / Encryption:** Automatic Base64 detection with a `🔓` decoder window to view, edit, and re-encode obfuscated data.
*   **📄 Integrated JSON Viewer & Editor:** Automatically detects JSON strings and provides a dedicated window with **Format (Pretty Print)**, **Minify**, and inline saving.
*   **🔍 Standalone JSON Diff Utility:** Compare two JSON snippets side-by-side with line-by-line diff highlighting, key sorting normalization, formatting, minifying, and swapping capabilities.
*   **🔍 Search, Filtering & Sorting:** Fast key/value search and multi-column sorting (Key, Type, Value).
*   **⭐ Favorites (Pinned Keys):** Pin critical keys to the top of the list with a star (★). Favorites persist across Editor sessions.
*   **🟢 Real-time Change Highlighting:** Newly added or modified keys visually flash with a green highlight tint in real time, automatically fading after a few seconds.
*   **🕵️‍♂️ Audit Log (Change Monitor):** Dedicated toggleable change history drawer that records every `Added`, `Modified`, or `Deleted` key event with precise timestamps `[HH:mm:ss]`, old vs. new value diffs, and search filtering.
*   **🔄 Auto-Refresh in Play Mode:** Automatically tracks and updates modified keys in real time while your game is running in Play Mode.
*   **📁 Import & Export:** Export currently filtered PlayerPrefs to a formatted JSON file or import them back for easy team sharing and testing.
*   **➕ Add & Delete Keys:** Easily add new keys of any type or delete individual keys, with a "Delete All" safeguard dialog.

---

## 📦 Installation

You can install this package via the **Unity Package Manager**:

1. Open Unity and navigate to **Window > Package Manager**.
2. Click the `+` button in the top-left corner.
3. Select **"Add package from git URL..."**.
4. Enter the repository URL:
   ```text
   https://github.com/gritsenkoandrey/player-prefs-editor.git
   ```
5. Click **Add**.

---

## 🚀 Usage

Open the tools via the Unity main menu:

*   **Tools > Utils > Player Prefs Editor** — Main PlayerPrefs manager window.
*   **Tools > Utils > JSON Diff & Minifier** — Standalone JSON comparison and formatting window.

### Main Editor Controls:
*   **Category Toggles (`Project` / `System`):** Switch between your project's custom save keys and Unity's internal system keys.
*   **Search Bar:** Filter keys and values instantly by typing in the search box.
*   **Inline Editing:** Double-click any cell in the **Value** column to modify it. Press `Enter` to save or `Esc` to cancel.
*   **Favorites:** Click the star (`★`) icon to pin important keys to the top.
*   **JSON Editor (`{}` button):** Appears automatically on string values that contain valid JSON. Opens a formatted JSON editor.
*   **Profiles Menu (`Profiles ▾`):**
    *   *Save Current State as Profile...* — Prompt to save a snapshot of all current keys under a custom name.
    *   *Apply > [Profile Name] (Replace All)* — Clears existing PlayerPrefs and restores the snapshot.
    *   *Apply > [Profile Name] (Merge)* — Overwrites matching keys while keeping unmentioned keys intact.
    *   *Manage > Overwrite / Delete* — Update or remove existing profiles.
    *   *Open Profiles Folder* — Opens the `UserSettings/PlayerPrefsProfiles/` folder in OS File Explorer/Finder.
*   **Auto-Refresh (`Auto` toggle):** Continuously polls for changes every second during Play Mode.
*   **Audit Log Toggle (Console icon):** Opens the collapsible **Audit Log** change monitor drawer at the bottom of the window to inspect real-time history of created, modified, or deleted keys with timestamps and value diffs.
*   **Export / Import:** Backup or transfer filtered keys to/from external `.json` files.

---

## 🛠 Compatibility & Requirements

*   **Unity Version:** Unity 2021.3 LTS or newer (requires UI Toolkit).
*   **Operating Systems:** Windows 10/11 & macOS.

---

## 📄 License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
