# Advanced PlayerPrefs Editor

A powerful, UI Toolkit based PlayerPrefs editor and viewer for Unity. 

This plugin provides a modern, fast, and feature-rich interface to view, edit, and manage your PlayerPrefs directly within the Unity Editor. It is designed to handle thousands of keys efficiently and offers tools that the default Unity Editor lacks.

## Features

*   **Modern UI Toolkit Interface:** Built with Unity's modern UI framework, ensuring high performance (via virtualization) even with thousands of keys.
*   **Cross-Platform Support (Editor):** Reads PlayerPrefs natively on both **Windows** (Registry) and **macOS** (plist files).
*   **Project vs. System Separation:** Automatically filters out Unity's internal system keys (like `unity.cloud_userid` or `unitygraphicsquality`), keeping your project's data clean and easy to find.
*   **Live Editing:** Double-click any value to edit it inline. Supports type validation for Int and Float.
*   **JSON Viewer & Editor:** Automatically detects JSON strings and provides a dedicated editor window with Pretty Print (Format) and Minify capabilities.
*   **Search, Filtering & Sorting:** Instantly search through keys and values. Click on column headers (Key, Type, Value) to sort the list alphabetically.
*   **Favorites (Pinned Keys):** Click the star (★) next to any key to pin it to the top of the list. Favorites are saved across Editor sessions.
*   **Auto-Refresh in Play Mode:** Toggle the Auto-Refresh button to automatically update the list when PlayerPrefs change while the game is running.
*   **Import / Export:** Export your current PlayerPrefs to a JSON file and import them back. Great for sharing save states or backing up data before testing.
*   **Add / Delete Keys:** Easily add new keys of any type or delete existing ones. Includes a "Delete All" safeguard.

## Installation

You can install this package via the Unity Package Manager using the Git URL.

1. Open Unity and go to **Window > Package Manager**.
2. Click the `+` button in the top left corner.
3. Select **"Add package from git URL..."**.
4. Enter the following URL:
   `https://github.com/gritsenkoandrey/player-prefs-editor.git`
5. Click **Add**.

## Usage

Once installed, you can open the editor window by navigating to:

**Tools > PlayerPrefs Editor**

### How to use:
*   **Switching Views:** Use the `Project` and `System` toggle buttons at the top to switch between your game's data and Unity's internal data.
*   **Sorting & Favorites:** Click column headers to sort. Click the star icon next to a key to pin it to the top.
*   **Editing:** Double-click on any value in the `Value` column to edit it. Press `Enter` to save or `Esc` to cancel.
*   **JSON Data:** If a string value contains JSON, a blue `{}` button will appear next to it. Click it to open the advanced JSON editor.
*   **Auto-Refresh:** Enable the Auto-Refresh toggle in the toolbar to see live changes while in Play Mode.
*   **Export/Import:** Use the Export button to save the *currently filtered* list of keys to a file. Use Import to load them back.

## Compatibility

*   Unity 2021.3 or newer (requires UI Toolkit).
*   Tested on Windows and macOS.

## License

MIT License. See the [LICENSE](LICENSE) file for details.