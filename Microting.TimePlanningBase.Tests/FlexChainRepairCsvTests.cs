// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Microting.TimePlanningBase.Infrastructure.Helpers;
using NUnit.Framework;

namespace Microting.TimePlanningBase.Tests;

[TestFixture]
public class FlexChainRepairCsvTests
{
    [Test]
    public void ReadRestore_ParsesEveryColumn()
    {
        var csv = "Id,SdkSitId,ExpectVersion,ExpectNettoHours,RestoreNettoHours,RestoreNettoHoursInSeconds,Reason\n"
                + "10,7,3,6.25,7.5,27000,recompute\n\n"
                + "11,7,1,-9.58,0,0,open-shift\n";
        var lines = FlexChainRepairCsv.ReadRestore(new StringReader(csv));
        Assert.That(lines, Is.EqualTo(new[]
        {
            new RestoreLine(10, 7, 3, 6.25, 7.5, 27000, "recompute"),
            new RestoreLine(11, 7, 1, -9.58, 0, 0, "open-shift"),
        }));
    }

    [Test]
    public void ReadExpected_ParsesEveryColumn()
    {
        var csv = "SdkSitId,Id,SumFlexStart,SumFlexEnd\n7,10,1.5,2.25\n";
        Assert.That(FlexChainRepairCsv.ReadExpected(new StringReader(csv)),
            Is.EqualTo(new[] { new ExpectedBalance(7, 10, 1.5, 2.25) }));
    }

    [Test]
    public void BeforeImage_RoundTrips()
    {
        var row = new BeforeImageRow(10, 7, 3, 5, 7.123456789, 25644, -0.376543211, -1356,
            12.5, 45000, 12.123456789, 43644);
        var sw = new StringWriter();
        FlexChainRepairCsv.WriteBeforeImage(sw, new[] { row }, header: true);
        Assert.That(FlexChainRepairCsv.ReadBeforeImage(new StringReader(sw.ToString())),
            Is.EqualTo(new[] { row }));
    }

    [Test]
    public void WrongHeader_Throws()
    {
        Assert.Throws<FormatException>(() =>
            FlexChainRepairCsv.ReadExpected(new StringReader("Id,SdkSitId,SumFlexStart,SumFlexEnd\n")));
    }

    [Test]
    public void WrongColumnCount_ThrowsWithLineNumber()
    {
        var ex = Assert.Throws<FormatException>(() =>
            FlexChainRepairCsv.ReadExpected(new StringReader("SdkSitId,Id,SumFlexStart,SumFlexEnd\n7,10,1.5\n")));
        Assert.That(ex!.Message, Does.Contain("2"));
    }

    [Test]
    public void NonFiniteNumber_Throws()
    {
        var restore = Assert.Throws<FormatException>(() => FlexChainRepairCsv.ReadRestore(new StringReader(
            "Id,SdkSitId,ExpectVersion,ExpectNettoHours,RestoreNettoHours,RestoreNettoHoursInSeconds,Reason\n"
            + "10,7,3,6.25,7.5,27000,recompute\n"
            + "11,7,1,NaN,0,0,open-shift\n")));
        var expected = Assert.Throws<FormatException>(() => FlexChainRepairCsv.ReadExpected(new StringReader(
            "SdkSitId,Id,SumFlexStart,SumFlexEnd\n7,10,1.5,Infinity\n")));
        Assert.Multiple(() =>
        {
            Assert.That(restore!.Message, Does.Contain("line 3").And.Contain("ExpectNettoHours"));
            Assert.That(expected!.Message, Does.Contain("line 2").And.Contain("SumFlexEnd"));
        });
    }

    [Test]
    public void Parsing_IgnoresCurrentCulture()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("da-DK");
            var csv = "SdkSitId,Id,SumFlexStart,SumFlexEnd\n7,10,1.5,-2.25\n";
            var e = FlexChainRepairCsv.ReadExpected(new StringReader(csv)).Single();
            Assert.That(e.SumFlexEnd, Is.EqualTo(-2.25));
            var sw = new StringWriter();
            FlexChainRepairCsv.WriteBeforeImage(sw,
                new[] { new BeforeImageRow(1, 1, 1, 1, 0.5, 1800, 0.5, 1800, 0, 0, 0.5, 1800) }, header: false);
            Assert.That(sw.ToString(), Does.Contain("0.5"));
            Assert.That(sw.ToString(), Does.Not.Contain("0,5"));
        }
        finally { CultureInfo.CurrentCulture = saved; }
    }
}
