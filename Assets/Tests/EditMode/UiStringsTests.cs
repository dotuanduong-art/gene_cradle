using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Gene.UI;
using NUnit.Framework;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // UI-1: Docs/Localization/UI.csv is complete, and every "#key" a UXML file uses exists in it (guards UI-2..4 too).
    public class UiStringsTests
    {
        private static string ProjectPath(string relative) => Path.Combine(Path.GetDirectoryName(Application.dataPath), relative);

        [Test]
        public void UiCsv_HeaderIsKeyViEn_EveryRowFilled_KeysUnique()
        {
            var rows = CsvTable.Parse(File.ReadAllText(ProjectPath("Docs/Localization/UI.csv")));
            CollectionAssert.AreEqual(new[] { "Key", "vi", "en" }, rows[0]);
            foreach (var row in rows.Skip(1))
            {
                Assert.AreEqual(3, row.Length, row[0]);
                Assert.IsTrue(row.All(f => f.Length > 0), $"empty field in '{row[0]}'");
            }
            var keys = rows.Skip(1).Select(r => r[0]).ToList();
            CollectionAssert.AllItemsAreUnique(keys);
        }

        [Test]
        public void EveryUxmlKey_ExistsInUiCsv()
        {
            var keys = CsvTable.Parse(File.ReadAllText(ProjectPath("Docs/Localization/UI.csv"))).Skip(1).Select(r => r[0]).ToHashSet();
            var files = Directory.GetFiles(ProjectPath("Assets/_Project/UI"), "*.uxml", SearchOption.AllDirectories);
            Assert.IsNotEmpty(files);
            foreach (var file in files)
                foreach (Match m in Regex.Matches(File.ReadAllText(file), "text=\"#([^\"]+)\""))
                    Assert.IsTrue(keys.Contains(m.Groups[1].Value), $"{Path.GetFileName(file)}: key '{m.Groups[1].Value}' missing from UI.csv");
        }

        [Test]
        public void UxmlFiles_HaveNoHardCodedVisibleText()
        {
            foreach (var file in Directory.GetFiles(ProjectPath("Assets/_Project/UI"), "*.uxml", SearchOption.AllDirectories))
                foreach (Match m in Regex.Matches(File.ReadAllText(file), "\\btext=\"([^\"]*)\""))
                    Assert.IsTrue(m.Groups[1].Value.StartsWith("#"), $"{Path.GetFileName(file)}: literal text '{m.Groups[1].Value}'");
        }
    }
}
