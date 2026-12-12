using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ozakboy.DirectoryTreeGenerator.Code
{
    /// <summary>
    /// Glob模式匹配器
    /// 用於檢查文件路徑是否符合指定的glob模式
    /// </summary>
    public static class GlobMatcher
    {
        /// <summary>
        /// 檢查路徑是否匹配指定的glob模式
        /// 比對前會先把路徑與模式中的分隔字元統一成 '/'，Windows 的反斜線路徑也能正確比對
        /// Checks whether a path matches the specified glob pattern.
        /// Separators in both the path and the pattern are normalized to '/' before matching,
        /// so Windows backslash paths match correctly.
        /// </summary>
        /// <param name="path">要檢查的路徑 / The path to check</param>
        /// <param name="pattern">glob 模式 / The glob pattern</param>
        /// <returns>是否匹配 / True if the path matches the pattern</returns>
        public static bool IsMatch(string path, string pattern)
        {
            if (path == null)
                throw new ArgumentNullException(nameof(path));
            if (pattern == null)
                throw new ArgumentNullException(nameof(pattern));

            string regex = GlobToRegex(NormalizeSeparators(pattern));
            return Regex.IsMatch(NormalizeSeparators(path), regex, RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 將路徑分隔字元（'\'、目錄分隔字元、替代目錄分隔字元）統一轉成 '/'
        /// Normalizes path separators ('\', the directory separator and the alternate directory separator) to '/'.
        /// </summary>
        private static string NormalizeSeparators(string value)
        {
            return value.Replace('\\', '/')
                        .Replace(Path.DirectorySeparatorChar, '/')
                        .Replace(Path.AltDirectorySeparatorChar, '/');
        }

        /// <summary>
        /// 判斷 StringBuilder 是否以指定字串結尾
        /// Checks whether the StringBuilder ends with the given text.
        /// </summary>
        private static bool EndsWith(StringBuilder sb, string text)
        {
            if (sb.Length < text.Length)
                return false;

            for (int k = 0; k < text.Length; k++)
            {
                if (sb[sb.Length - text.Length + k] != text[k])
                    return false;
            }

            return true;
        }

        /// <summary>
        /// 將glob模式轉換為正則表達式（輸入的分隔字元必須已統一為 '/'）
        /// Converts a glob pattern to a regular expression (separators must already be '/').
        /// </summary>
        private static string GlobToRegex(string glob)
        {
            var sb = new StringBuilder("^");

            for (int i = 0; i < glob.Length; i++)
            {
                char c = glob[i];

                if (c == '*' && i + 1 < glob.Length && glob[i + 1] == '*')
                {
                    // 連續的 ** 視為一個萬用段
                    int end = i + 2;
                    bool atSegmentStart = i == 0 || glob[i - 1] == '/';

                    if (atSegmentStart && end < glob.Length && glob[end] == '/')
                    {
                        // 開頭或中間的 **/ :匹配零或多個目錄層
                        sb.Append("(?:.*/)?");
                        i = end; // 一併吃掉後面的 '/'
                    }
                    else if (atSegmentStart && end == glob.Length)
                    {
                        // 前面若是連續的 **/ (例如 a/**/**),先退回,讓結尾 ** 統一處理
                        const string anyDirs = "(?:.*/)?";
                        while (EndsWith(sb, anyDirs))
                            sb.Length -= anyDirs.Length;

                        if (sb.Length == 1)
                        {
                            // 整個 pattern 只有 ** (或 **/**):匹配所有路徑
                            sb.Append(".*");
                        }
                        else
                        {
                            // 結尾的 /** :匹配目錄本身與其下任意深度
                            sb.Length--; // 此時最後一個字元必為前一段輸出的 '/'
                            sb.Append("(?:/.*)?");
                        }
                        i = end - 1;
                    }
                    else
                    {
                        // 夾在檔名中間的 ** (例如 a**b),退化成單層的 *
                        sb.Append("[^/]*");
                        i = end - 1;
                    }
                }
                else if (c == '*')
                {
                    sb.Append("[^/]*"); // * 匹配單層的任意字符
                }
                else if (c == '?')
                {
                    sb.Append("[^/]"); // ? 匹配單層的單個字符
                }
                else
                {
                    sb.Append(Regex.Escape(c.ToString()));
                }
            }

            sb.Append('$');
            return sb.ToString();
        }
    }
}
