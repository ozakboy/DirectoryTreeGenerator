# DirectoryTreeGenerator

English | [繁體中文](https://github.com/ozakboy/DirectoryTreeGenerator/blob/main/README_zh-TW.md)

[![NuGet](https://img.shields.io/nuget/v/ozakboy.DirectoryTreeGenerator.svg)](https://www.nuget.org/packages/ozakboy.DirectoryTreeGenerator/)

DirectoryTreeGenerator is a .NET library that generates directory structure documents in Markdown. It turns a project folder or any directory into a clear tree. It supports custom icons, ignore rules, and statistics.

## Features

- 🎯 Scans a directory and generates a Markdown tree
- 📁 Supports custom icons for directories and files
- 🔍 Offers flexible ignore rules for files, directories, extensions, and glob patterns
- 📊 Reports statistics such as file count, total size, and file type distribution
- ⚡ Processes the file system efficiently
- 🛠️ Targets several .NET platforms (.NET Standard 2.0/2.1, .NET 6.0-8.0, .NET Framework 4.6.2)

## Quick Start

### Install the package

Use the NuGet Package Manager:
```bash
Install-Package ozakboy.DirectoryTreeGenerator
```

Or use the .NET CLI:
```bash
dotnet add package ozakboy.DirectoryTreeGenerator
```

### Basic usage

```csharp
using ozakboy.DirectoryTreeGenerator;

// Create a generator with the default configuration
var generator = new DirectoryTreeGenerator();

// Generate the directory tree
generator.GenerateTree(
    "C:\\YourProject",     // The root directory to scan
    "C:\\Output"           // The output directory
);
```

### Use a configuration file

1. Create a `directorytree.json` file in your project root:

```json
{
  "outputFileName": "DirectoryStructure.md",
  "includeFileSize": true,
  "includeLastModified": true,
  "includeStatistics": true,
  "sortDirectoriesFirst": true,
  "ignorePatterns": [
    "**/bin/**",
    "**/obj/**",
    "**/.vs/**"
  ],
  "fileExtensionIcons": {
    ".cs": "📝",
    ".json": "📋",
    ".md": "📄"
  }
}
```

2. Initialize the generator with the configuration file:

```csharp
using ozakboy.DirectoryTreeGenerator;

// Use an explicit configuration file path
var generator = new DirectoryTreeGenerator("path/to/directorytree.json");
generator.GenerateTree("C:\\YourProject", "C:\\Output");
```

Without a path, the generator looks for `directorytree.json` in the current directory, the project root, and the executable directory. It falls back to the default configuration when the file is missing or invalid:

```csharp
using ozakboy.DirectoryTreeGenerator;

// Search for the configuration file automatically
var generator = new DirectoryTreeGenerator();
generator.GenerateTree("C:\\YourProject", "C:\\Output");
```

## Configuration

### GeneratorConfig properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| OutputFileName | string | "DirectoryStructure.md" | Output file name |
| DirectoryPrefix | string | "📁" | Icon for directories |
| DefaultFilePrefix | string | "📄" | Default icon for files |
| IndentSpaces | int | 2 | Number of indent spaces |
| IncludeHeader | bool | true | Whether to include a header |
| HeaderText | string | "# Project Directory Structure" | Header text |
| IncludeFileSize | bool | false | Whether to show file sizes |
| IncludeLastModified | bool | false | Whether to show last modified times |
| IncludeStatistics | bool | false | Whether to include statistics |
| SortDirectoriesFirst | bool | true | Whether to list directories before files |

### Ignore rules

The generator supports several kinds of ignore rules:

```json
{
  "ignorePatterns": ["**/temp/**"],
  "ignoreDirectories": ["node_modules", "bin"],
  "ignoreFiles": ["thumbs.db"],
  "ignoreExtensions": [".log", ".tmp"]
}
```

The `ignorePatterns` glob rules work as follows:

- `**/` matches any number of directory levels, including zero.
- A trailing `/**` matches the directory itself and everything below it at any depth. For example, `**/bin/**` ignores every `bin` directory.
- `*` matches any characters within one path segment. `?` matches one character within one path segment.
- Both `/` and `\` work as path separators. The matcher normalizes them before matching.
- Matching ignores letter case.

## Output example

```markdown
# Project Directory Structure

📁 src/
  📝 Program.cs (2.5 KB) - 2024-03-15 14:30:00
  📋 Config.json (1.2 KB) - 2024-03-15 14:25:00
📁 tests/
  📝 UnitTests.cs (3.8 KB) - 2024-03-15 14:35:00

## 目錄統計資訊
- 總目錄數：2
- 總文件數：3
- 總大小：7.5 KB
- 最後更新：2024-03-15 14:35:00

### 文件類型統計
- .cs：2 個文件
- .json：1 個文件
```

The statistics section currently uses Traditional Chinese labels.

## Advanced features

### Custom file icons

Set a dedicated icon for each file extension:

```json
{
  "fileExtensionIcons": {
    ".cs": "📝",
    ".json": "📋",
    ".md": "📄",
    ".txt": "📃",
    ".xml": "📰",
    ".png": "🖼️",
    ".jpg": "🖼️",
    ".pdf": "📚",
    ".zip": "📦",
    ".exe": "⚙️",
    ".dll": "🔧"
  }
}
```

### Configure in code

You can also build the configuration in code:

```csharp
using ozakboy.DirectoryTreeGenerator;
using ozakboy.DirectoryTreeGenerator.Configurations;

var config = new GeneratorConfig
{
    OutputFileName = "MyDirectoryTree.md",
    IncludeFileSize = true,
    IncludeLastModified = true,
    IncludeStatistics = true,
    SortDirectoriesFirst = true,
    IgnorePatterns = new[] { "**/bin/**", "**/obj/**" }
};

var generator = new DirectoryTreeGenerator(config);
```

## Supported platforms

- .NET Standard 2.0
- .NET Standard 2.1
- .NET 6.0
- .NET 7.0
- .NET 8.0
- .NET Framework 4.6.2
