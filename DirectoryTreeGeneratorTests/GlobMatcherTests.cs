using ozakboy.DirectoryTreeGenerator;
using ozakboy.DirectoryTreeGenerator.Code;
using ozakboy.DirectoryTreeGenerator.Configurations;

namespace DirectoryTreeGeneratorTests
{
    /// <summary>
    /// GlobMatcher 路徑分隔字元測試
    /// 驗證 Windows 反斜線路徑與預設忽略規則能正確比對
    /// </summary>
    [TestClass]
    public class GlobMatcherTests
    {
        /// <summary>
        /// Windows 反斜線路徑應命中預設忽略規則
        /// </summary>
        [DataTestMethod]
        [DataRow(@"src\bin\MyShop.dll", "**/bin/**")]
        [DataRow(@"src\obj\x.cs", "**/obj/**")]
        [DataRow(@"bin\x", "**/bin/**")]
        [DataRow(@"obj\x", "**/obj/**")]
        [DataRow(@"src\app\.vs\settings.json", "**/.vs/**")]
        [DataRow(@"src\MyShop.csproj.user", "**/*.user")]
        [DataRow(@"a\b\c\bin\x.dll", "**/bin/**")]
        public void IsMatch_BackslashPath_MatchesDefaultPattern(string path, string pattern)
        {
            Assert.IsTrue(GlobMatcher.IsMatch(path, pattern), $"'{path}' 應符合 '{pattern}'");
        }

        /// <summary>
        /// 不該被忽略的路徑不能被誤殺
        /// </summary>
        [DataTestMethod]
        [DataRow(@"src\binary\a.cs", "**/bin/**")]
        [DataRow(@"src\Program.cs", "**/bin/**")]
        [DataRow(@"src\Program.cs", "**/obj/**")]
        [DataRow(@"src\object\a.cs", "**/obj/**")]
        [DataRow(@"src\mybin\a.cs", "**/bin/**")]
        [DataRow(@"src\Program.cs", "**/*.user")]
        public void IsMatch_BackslashPath_DoesNotMatchUnrelatedPath(string path, string pattern)
        {
            Assert.IsFalse(GlobMatcher.IsMatch(path, pattern), $"'{path}' 不應符合 '{pattern}'");
        }

        /// <summary>
        /// 正斜線路徑行為維持不變
        /// </summary>
        [DataTestMethod]
        [DataRow("src/bin/MyShop.dll", "**/bin/**", true)]
        [DataRow("bin/x", "**/bin/**", true)]
        [DataRow("src/binary/a.cs", "**/bin/**", false)]
        public void IsMatch_ForwardSlashPath_BehaviorUnchanged(string path, string pattern, bool expected)
        {
            Assert.AreEqual(expected, GlobMatcher.IsMatch(path, pattern));
        }

        /// <summary>
        /// 使用者把 pattern 寫成反斜線也應等同正斜線
        /// </summary>
        [DataTestMethod]
        [DataRow(@"src\bin\MyShop.dll", @"**\bin\**", true)]
        [DataRow("src/bin/MyShop.dll", @"**\bin\**", true)]
        [DataRow(@"src\binary\a.cs", @"**\bin\**", false)]
        public void IsMatch_BackslashPattern_TreatedAsForwardSlash(string path, string pattern, bool expected)
        {
            Assert.AreEqual(expected, GlobMatcher.IsMatch(path, pattern));
        }

        /// <summary>
        /// 結尾 ** 要遞迴比對任意深度,並且命中目錄本身
        /// </summary>
        [DataTestMethod]
        [DataRow("src/bin/Debug/net8.0/x.dll", "**/bin/**", true)]
        [DataRow(@"src\bin\Debug\net8.0\x.dll", "**/bin/**", true)]
        [DataRow("src/bin", "**/bin/**", true)]
        [DataRow("bin", "**/bin/**", true)]
        [DataRow(@"src\bin", "**/bin/**", true)]
        [DataRow("src/binary/Debug/a.cs", "**/bin/**", false)]
        [DataRow("src/mybin/x/a.cs", "**/bin/**", false)]
        [DataRow("a/b/c.user", "**/*.user", true)]
        [DataRow("a/b.user/c.cs", "**/*.user", false)]
        [DataRow("a/x/b/c.txt", "a/**/c.txt", true)]
        [DataRow("b/x/c.txt", "a/**/c.txt", false)]
        [DataRow("a/b/c.txt", "a/**/c.txt", true)]
        [DataRow("a/c.txt", "a/**/c.txt", true)]
        [DataRow("a/x/y/c.txt", "a/**/c.txt", true)]
        [DataRow("src/a.cs", "src/*.cs", true)]
        [DataRow("src/x/a.cs", "src/*.cs", false)]
        [DataRow("src/a.cs", "src/?.cs", true)]
        [DataRow("src/ab.cs", "src/?.cs", false)]
        public void IsMatch_TrailingDoubleStar_RecursesAnyDepth(string path, string pattern, bool expected)
        {
            Assert.AreEqual(expected, GlobMatcher.IsMatch(path, pattern), $"'{path}' vs '{pattern}'");
        }

        /// <summary>
        /// 連續的 ** 不可退化(例如 **/** 與 a/**/**)
        /// </summary>
        [DataTestMethod]
        [DataRow("a", "**/**", true)]
        [DataRow("a/b/c", "**/**", true)]
        [DataRow("a", "a/**/**", true)]
        [DataRow("a/b", "a/**/**", true)]
        [DataRow("a/b/c", "a/**/**", true)]
        [DataRow("b/a", "a/**/**", false)]
        [DataRow("a/b/c", "**", true)]
        [DataRow("a/b/c/d.txt", "a/**/**/d.txt", true)]
        [DataRow("a/d.txt", "a/**/**/d.txt", true)]
        public void IsMatch_ConsecutiveDoubleStar_DoesNotDegrade(string path, string pattern, bool expected)
        {
            Assert.AreEqual(expected, GlobMatcher.IsMatch(path, pattern), $"'{path}' vs '{pattern}'");
        }

        /// <summary>
        /// 真正依賴分隔字元正規化的案例:正規化後 * 不跨 /
        /// </summary>
        [DataTestMethod]
        [DataRow(@"src\a.user\b.cs", "**/*.user", false)]
        [DataRow(@"src\bin\x", "src/bin/x", true)]
        [DataRow(@"src\bin\x", @"src\bin\x", true)]
        [DataRow(@"src\xbin\x", "src/bin/x", false)]
        [DataRow(@"src\a\b.cs", "src/*.cs", false)]
        [DataRow(@"src\a.cs", "src/?.cs", true)]
        [DataRow(@"src\a.cs", "*.cs", false)]
        [DataRow(@"src\a.user", "*.user", false)]
        [DataRow(@"a\b", "?", false)]
        public void IsMatch_BackslashPath_DependsOnNormalization(string path, string pattern, bool expected)
        {
            Assert.AreEqual(expected, GlobMatcher.IsMatch(path, pattern), $"'{path}' vs '{pattern}'");
        }

        /// <summary>
        /// 端對端:在暫存目錄建真實結構,預設忽略規則要擋掉 bin / obj,保留其他檔案
        /// </summary>
        [TestMethod]
        public void GenerateTree_DefaultIgnorePatterns_IgnoresBinAndObjOnDisk()
        {
            string root = Path.Combine(Path.GetTempPath(), "DtgGlobTests", Guid.NewGuid().ToString());
            string output = Path.Combine(root, "_out");
            string originalCwd = Directory.GetCurrentDirectory();

            try
            {
                Directory.CreateDirectory(Path.Combine(root, "src", "bin"));
                Directory.CreateDirectory(Path.Combine(root, "src", "obj"));
                Directory.CreateDirectory(Path.Combine(root, "src", "binary"));
                Directory.CreateDirectory(Path.Combine(root, "bin"));
                Directory.CreateDirectory(Path.Combine(root, "src", "bin", "Debug", "net8.0"));
                File.WriteAllText(Path.Combine(root, "src", "bin", "Debug", "net8.0", "deepfile.dll"), "x");
                File.WriteAllText(Path.Combine(root, "src", "bin", "MyShop.dll"), "x");
                File.WriteAllText(Path.Combine(root, "src", "obj", "x.cs"), "x");
                File.WriteAllText(Path.Combine(root, "bin", "rootbin.dat"), "x");
                File.WriteAllText(Path.Combine(root, "src", "binary", "a.cs"), "x");
                File.WriteAllText(Path.Combine(root, "src", "Program.cs"), "x");

                // 相對路徑是以目前工作目錄為基準,所以把工作目錄切到掃描根目錄
                Directory.SetCurrentDirectory(root);

                var config = new GeneratorConfig
                {
                    OutputFileName = "tree.md",
                    IgnorePatterns = DirectoryTreeUtils.GetDefaultIgnorePatterns()
                };
                new DirectoryTreeGenerator(config).GenerateTree(root, output);

                string content = File.ReadAllText(Path.Combine(output, "tree.md"));

                Assert.IsFalse(content.Contains("MyShop.dll"), "src/bin 內的檔案應被忽略");
                Assert.IsFalse(content.Contains("📁 bin/"), "bin 目錄本身應在目錄層級就被剪掉");
                Assert.IsFalse(content.Contains("📁 obj/"), "obj 目錄本身應在目錄層級就被剪掉");
                Assert.IsFalse(content.Contains("deepfile.dll"), "src/bin 深層檔案應被忽略");
                Assert.IsFalse(content.Contains("net8.0"), "src/bin 的子目錄應被剪掉");
                Assert.IsFalse(content.Contains("x.cs"), "src/obj 內的檔案應被忽略");
                Assert.IsFalse(content.Contains("rootbin.dat"), "根目錄 bin 內的檔案應被忽略");
                Assert.IsTrue(content.Contains("a.cs"), "src/binary 不應被誤殺");
                Assert.IsTrue(content.Contains("Program.cs"), "一般檔案應保留");
            }
            finally
            {
                Directory.SetCurrentDirectory(originalCwd);
                if (Directory.Exists(root))
                    Directory.Delete(root, true);
            }
        }
    }
}
