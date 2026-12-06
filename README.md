# Dupe Clear
A duplicate file cleaner for Windows and Linux.

![Screenshot](screenshot.jpg?raw=true)

## Features

- Find duplicate files in any folder.
- Use search filters such as extension, modification date etc. to find files quickly.
- Select and delete duplicate files using a range of criteria.

## Installing

### Windows

Download and run the setup program and follow its instructions.

### Linux

Prebuilt binaries are not provided, and the application must be built from the source. Follow the instructions provided below.

## Building

__Requirements:__ [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

Clone the repository, `cd` into the root directory and execute `dotnet build DupeClear.Desktop`. The application executable can be found in `DupeClear.Desktop/bin/Debug/net10.0`.

## Project Structure

- **DupeClear.Core** – Contains the shared models, services, and interfaces for finding duplicate files, managing search options and results, and supporting the application’s core behavior.
- **DupeClear.UI** – Implements the cross-platform Avalonia user interface, including views, view models, resources, and platform-specific service selection.
- **DupeClear.Desktop** – Provides the cross-platform desktop executable and startup entry point for running the application on Windows and Linux.
- **DupeClear.Native.Windows** – Supplies Windows-specific file, window, icon, thumbnail, and shell-integration functionality through native APIs.
- **DupeClear.Native.Linux** – Provides Linux-specific file operations, including opening files and directories, moving files to Trash, and generating basic file descriptions and previews.

## Contributions

_Currently not actively accepting contributions._
