# Webkolog Downloader

**Version:** 1.0 Final

**Created Date:** 2017-06-04

**Last Updated:** 2017-06-04

**Created By:** Ali Mantar (Ali Candan) ([@webkolog](https://github.com/webkolog))

**Website:** [http://webkolog.net](http://webkolog.net)

**Copyright:** (c) 2017 Ali Mantar (Ali Candan)

**License:** MIT License ([http://mit-license.org](http://mit-license.org))

---

**Webkolog Downloader** is a powerful, user-friendly, and feature-rich download manager crafted to streamline and revolutionize your internet download processes. Designed to eliminate tedious link hunting, it allows you to instantly extract URLs from any text content or directly from your clipboard to build an organized download queue. With complete control over folder paths, sequential sorting, and download states, Webkolog Downloader keeps your files faster, more organized, and fully under your command.

## Technical Specifications

* 💻 **Operating System:** Windows (7 / 8 / 10 / 11)
* ⚙️ **Technologies Used:** C# (.NET Framework 4.5 and above)
* 📦 **File Size:** 756 KB
* 🌐 **Multi-language Support:** English, Turkish, German, French, Italian, Spanish, Portuguese, Russian, and Azerbaijani.

## Features

* 🧠 **Smart URL Extraction:** Automatically detects and extracts valid download URLs from any text block or directly from your clipboard.
* 📁 **Flexible Directory Management:** Easily set and change your preferred destination folder to keep your downloaded files exactly where you want them.
* ⏳ **Sequential Download Queue:** Download multiple files in a specified, orderly fashion to maximize bandwidth efficiency and maintain file organization.
* 💾 **List Saving & Loading:** Export your custom download queues using the custom `.wdf` (Webkolog Downloaded File) extension, allowing you to resume your lists anytime.
* 📊 **Customizable Table View:** Tailor the main interface grid by adding, removing, or reordering columns like *File Name*, *Size*, *Status*, and *Time Left*.
* 🔼 **Priority Control:** Manually adjust the order of items in your queue by moving links up or down with simple controls.
* 🛑 **Comprehensive Playback Controls:** Gain full command over your active transfers with the ability to pause, stop, or completely cancel ongoing downloads.

## Installation & Setup

1. Clone or download this repository to your local machine:
```bash
   git clone https://github.com/webkolog/webkolog-downloader.git
```
2. Open the solution file (`.sln`) in **Visual Studio**.
3. Ensure you have **.NET Framework 4.5** or higher targeting pack installed.
4. Build the project in `Release` or `Debug` mode to generate the executable (`.exe`) file.

## Usage Overview

### Adding Links

You can copy any text containing links or a direct URL to your clipboard. Webkolog Downloader will catch valid URLs and allow you to swiftly push them into the main download grid.

### Managing the Queue

* Use the **Up/Down** controls to rearrange which file gets prioritized first.
* Right-click or use the top menu bar to **Pause**, **Stop**, or **Resume** active downloads.
* Save your progress before closing by exporting your session as a `.wdf` file via `File > Save List`.

## Contributing

Contributions are welcome! If you find bugs, UI layout flaws, or want to add support for new languages, feel free to open an issue or submit a pull request.

## Support

For questions, troubleshooting, or general inquiries regarding Webkolog Downloader, please visit the GitHub issues page or contact the author via [http://webkolog.net](http://webkolog.net).

## License

This project is open-source software licensed under the [MIT license](http://mit-license.org/).
