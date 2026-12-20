# Windows File Organizer

A Windows Forms desktop application built in C# that automatically scans and organizes cluttered folders into neat category subfolders—with live preview, custom rules, collision-safe moving, and full undo support.

Designed with a multi-layered **Object-Oriented Programming (OOP)** architecture and in-memory state management (no external database required).

## Features

* **Preview Before Moving:** Scan any folder to inspect which files match active rules and where they will go before making any changes on disk.
* **6 Built-in Categories:** Comes pre-configured with rules for **Images**, **Documents**, **Archives**, **Videos**, **Audios**, and **Installers**. Target folders are only created when matching files exist.
* **Custom Rules:** Add your own folder rules with comma-separated extensions, toggle any rule on/off on the fly, or remove custom rules anytime.
* **Collision-Safe File Moving:** Never overwrites existing files—if a file with the same name already exists in the destination, it safely renames it (`report_1.pdf`, `report_2.pdf`, etc.).
* **Multi-Step Undo & Cleanup:** Restore moved files back to their original locations in one click. Any newly created subfolder that becomes empty after undoing is automatically removed.
* **Session History:** Tracks all move and undo actions with timestamps and results.

## Architecture & Solution Structure

The solution is split into three projects to separate core domain logic, application services, and the user interface:

```text
WindowsFileOrganizer/
├── WindowsFileOrganizer.Core/          # Domain models, abstractions, rules, and file operations
│   ├── Interfaces/
│   │   └── IFileOperation.cs           # Contract for executable/undoable file operations
│   ├── Abstract/
│   │   └── FileRule.cs                 # Abstract base class for all categorization rules
│   ├── Rules/
│   │   ├── ImageRule.cs
│   │   ├── DocumentRule.cs
│   │   ├── ArchiveRule.cs
│   │   ├── VideoRule.cs
│   │   ├── AudioRule.cs
│   │   ├── InstallerRule.cs
│   │   └── CustomRule.cs
│   └── Operations/
│       └── MoveFileOperation.cs        # Physical file move, collision handling, and undo logic
│
├── WindowsFileOrganizer.Services/      # Application logic and orchestration
│   ├── DefaultRuleFactory.cs           # Initializes the default set of rules
│   └── FolderOrganizerService.cs       # Scanning, rule matching, batch execution, undo stack & history
│
└── WindowsFileOrganizer.UI/            # Dark-mode Windows Forms interface
    ├── MainForm.cs                     # Main dashboard (Files, Rules, History views)
    └── AddRuleForm.cs                  # Modal dialog for creating validated custom rules
```

## OOP Principles Applied

| Principle | Implementation in This Project |
| :--- | :--- |
| **Interface** | `IFileOperation` defines the `Execute()` and `Undo()` contract implemented by `MoveFileOperation`. |
| **Abstract Class** | `FileRule` defines shared state (`TargetFolder`, `IsActive`), helper logic (`NormalizeExtension`), and abstract members (`IsMatch`, `ExtensionsDisplay`). |
| **Inheritance** | `ImageRule`, `DocumentRule`, `ArchiveRule`, `VideoRule`, `AudioRule`, `InstallerRule`, and `CustomRule` all inherit from `FileRule`. |
| **Virtual / Override** | `FileRule.GetDescription()` is `virtual`; most subclasses override it, while `ArchiveRule` intentionally uses the base implementation. |
| **Polymorphism** | `FolderOrganizerService` evaluates rules via `List<FileRule>` (`rule.IsMatch(...)`) and executes operations via `List<IFileOperation>` (`op.Execute()` / `op.Undo()`) without knowing concrete types. |
| **Encapsulation** | `FileRule` and `CustomRule` validate folder names and extensions against empty or invalid Windows characters. `MoveFileOperation` protects its state (`Status`, `CanExecute`, `IsExecuted`) with `private set`. |
| **Constructor Overloading** | `CustomRule` provides overloaded constructors accepting either a `List<string>` or a comma-separated `string` via `: this(...)`. |

## Getting Started

### Prerequisites

* Windows 10 / 11
* [.NET SDK](https://dotnet.microsoft.com/download) (Windows Desktop Runtime)
* Visual Studio (with **.NET desktop development** workload)

## Running the Application

### Option 1: Download & Run .exe (Recommended)

No Visual Studio or .NET SDK installation is required:

1. Open the [Releases](https://github.com/daukey/WindowsFileOrganizer/releases/latest) page.
2. Download `WindowsFileOrganizer.exe` from the **Assets** section.
3. Run the executable directly.

> **Warning:** Because this is an unsigned executable, Windows SmartScreen may show a warning on the first launch. Click **More info → Run anyway** to proceed.

### Option 2: Build from Source

1. Clone the repository:

   ```bash
   git clone [https://github.com/daukey/WindowsFileOrganizer.git](https://github.com/daukey/WindowsFileOrganizer.git)
   ```

2. Open `WindowsFileOrganizer.slnx` in Visual Studio.
3. Set **`WindowsFileOrganizer.UI`** as the Startup Project (if not already selected).
4. Press `F5` to build and run.

## Usage

1. Click **Browse...** to select a folder you want to organize (the folder is scanned automatically).
2. Review the file list and target folders in the **Files** view.
3. Click **Move Files** to organize all matched files, or **Undo** to revert the last batch.
4. Switch to the **Rules** view to enable/disable built-in rules, click **+ Add Rule** to create a custom rule, or select a custom rule and click **Remove Rule**.
5. Check the **History** view for a log of all actions performed during the session.

## License

This project was developed for educational purposes.
