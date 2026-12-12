# Changelog / 更新日誌

## [1.0.1] - 2026-12-13

### Fixed
- Default glob ignore rules such as `**/bin/**` and `**/obj/**` did not work on Windows. The path from `Path.GetRelativePath` uses backslashes, but the glob matcher only understood `/`. `GlobMatcher.IsMatch` now normalizes path separators in both the path and the pattern before matching.
- Patterns written with backslashes, such as `**\bin\**`, now work the same as `**/bin/**`.
- A trailing `/**` now also matches the directory itself. Ignored directories such as `bin` and `obj` no longer stay in the tree as empty folders. A trailing `**` also matches any depth now. This makes the default rules work as designed.
- Consecutive wildcards such as `**/**` and `a/**/**` now match as expected.

### Changed
- `?` no longer matches `/`. It matches one character inside a single path segment.
- A pattern that contains only `**` now matches every path across directories.
- Every `\` in a pattern or path now counts as a path separator. This also applies on Linux, where a file name can contain a literal `\`.
- A `**` that does not sit on a path segment boundary, such as `a**`, now behaves like `*`.

### Improved
- README samples now include the required `using` directives.
- The README is now available in English and Traditional Chinese.
- README examples no longer declare the same variable twice. The statistics sample now matches the real output.

### Technical
- The NuGet package now ships symbols in the `.snupkg` format.

### 問題修正
- 修正 Windows 上預設 glob 忽略規則（例如 `**/bin/**`、`**/obj/**`）無效的問題。`Path.GetRelativePath` 回傳的路徑使用反斜線，但 glob 比對器只認 `/`。`GlobMatcher.IsMatch` 現在會在比對前，把路徑與模式中的分隔字元統一成 `/`。
- 使用者把模式寫成反斜線（例如 `**\bin\**`）時，現在與 `**/bin/**` 行為一致。
- 結尾的 `/**` 現在也會命中目錄本身，被忽略的 `bin`、`obj` 不會再以空目錄留在樹中。結尾的 `**` 也會比對任意深度。這項修正讓預設規則符合原本的設計。
- 連續的萬用字元（例如 `**/**`、`a/**/**`）現在能正確比對。

### 行為變更
- `?` 不再匹配 `/`，只匹配單一路徑段內的一個字元。
- 整個模式只有 `**` 時，現在會跨目錄匹配所有路徑。
- 模式與路徑中的 `\` 一律視為路徑分隔字元。在 Linux 上，檔名含字面 `\` 時也一樣。
- `**` 不在路徑段邊界時（例如 `a**`），行為等同 `*`。

### 功能優化
- README 範例補上必要的 `using` 指令。
- README 現在提供英文與繁體中文兩個版本。
- README 範例不再重複宣告同一個變數，統計資訊範例也與實際輸出一致。

### 技術改進
- NuGet 套件的符號包改用 `.snupkg` 格式。

## [1.0.0] - 2024-11-19

- Initial release. / 首次發佈。
