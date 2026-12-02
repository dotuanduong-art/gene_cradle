using Gene.UI;
using NUnit.Framework;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // UI-1: the pure helpers behind the menus.
    public class UiPureTests
    {
        [TestCase(640, 360, 1)]
        [TestCase(1280, 720, 2)]
        [TestCase(1920, 1080, 3)]
        [TestCase(1920, 1000, 2)] // height limits it: 1000 / 360 = 2
        [TestCase(1000, 1080, 1)] // width limits it
        [TestCase(300, 200, 1)] // never below 1
        public void UIScaler_Factor_IsWholeNumberThatFitsBothAxes(int width, int height, int expected) =>
            Assert.AreEqual(expected, UIScaler.Factor(width, height));

        [Test]
        public void UIFormat_PlayTime_IsHoursAndTwoDigitMinutes()
        {
            Assert.AreEqual("0:00", UIFormat.PlayTime(0f));
            Assert.AreEqual("0:59", UIFormat.PlayTime(59f * 60f + 59f));
            Assert.AreEqual("1:05", UIFormat.PlayTime(3900f));
            Assert.AreEqual("0:00", UIFormat.PlayTime(-5f));
        }

        [Test]
        public void UIFormat_Percent_RoundsDownAndGuardsEmptyMap()
        {
            Assert.AreEqual(33, UIFormat.Percent(1, 3));
            Assert.AreEqual(100, UIFormat.Percent(5, 5));
            Assert.AreEqual(0, UIFormat.Percent(2, 0));
        }

        [Test]
        public void Csv_ParsesQuotesCommasNewlinesAndBom()
        {
            var rows = CsvTable.Parse("﻿Key,vi,en\r\na.b,\"Xin, chào\",\"say \"\"hi\"\"\"\n\nc,\"line1\nline2\",x\n");
            Assert.AreEqual(3, rows.Count);
            CollectionAssert.AreEqual(new[] { "Key", "vi", "en" }, rows[0]);
            CollectionAssert.AreEqual(new[] { "a.b", "Xin, chào", "say \"hi\"" }, rows[1]);
            CollectionAssert.AreEqual(new[] { "c", "line1\nline2", "x" }, rows[2]);
        }

        [Test]
        public void Csv_KeepsEmptyFields_AndLastRowWithoutNewline()
        {
            var rows = CsvTable.Parse("k,,en");
            CollectionAssert.AreEqual(new[] { "k", "", "en" }, rows[0]);
        }

        [Test]
        public void NavStepper_StepsOnceUntilReleased_AlongDominantAxis()
        {
            var nav = new NavStepper();
            Assert.AreEqual(new Vector2Int(0, -1), nav.Poll(new Vector2(0.2f, -1f)));
            Assert.AreEqual(Vector2Int.zero, nav.Poll(new Vector2(0f, -1f)), "held: no repeat");
            Assert.AreEqual(Vector2Int.zero, nav.Poll(Vector2.zero));
            Assert.AreEqual(new Vector2Int(1, 0), nav.Poll(new Vector2(1f, 0.3f)));
        }
    }
}
