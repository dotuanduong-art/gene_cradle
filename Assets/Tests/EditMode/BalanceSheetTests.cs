using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Gene.Editor;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    public class BalanceSheetTests
    {
        private const string Csv =
            "Thông số,Giá trị,Ghi chú,Id\n" +
            "Tốc độ,6.5,\"Thân mềm: +20%, Vỏ: −15%\",swim_speed\n" +
            "Máu,5,,start_health\n" +
            "Tổng,11.5,,\n";

        private static BalanceSheet Sheet() => BalanceSheet.Parse("Người chơi", Csv);

        [Test]
        public void Decimal_ParsesWithDot_EvenOnVietnameseLocale()
        {
            var previous = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("vi-VN");
            try
            {
                Assert.AreEqual(6.5f, Sheet().GetFloat("swim_speed", "Giá trị"));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [Test]
        public void QuotedCell_KeepsCommaInside()
        {
            Assert.AreEqual("Thân mềm: +20%, Vỏ: −15%", Sheet().GetText("swim_speed", "Ghi chú"));
        }

        [Test]
        public void RowWithoutId_IsSkipped()
        {
            CollectionAssert.AreEquivalent(new[] { "swim_speed", "start_health" }, Sheet().Ids);
        }

        [Test]
        public void MissingId_ThrowsNamingTheId()
        {
            var ex = Assert.Throws<KeyNotFoundException>(() => Sheet().GetFloat("swim_acceleration", "Giá trị"));
            StringAssert.Contains("swim_acceleration", ex.Message);
            StringAssert.Contains("Người chơi", ex.Message);
        }

        [Test]
        public void UnusedIds_ListsIdsNeverRead()
        {
            var sheet = Sheet();
            sheet.GetInt("start_health", "Giá trị");

            CollectionAssert.AreEquivalent(new[] { "swim_speed" }, sheet.UnusedIds);
        }
    }
}
