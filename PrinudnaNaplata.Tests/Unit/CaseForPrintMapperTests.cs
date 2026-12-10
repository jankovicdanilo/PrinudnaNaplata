using System.Globalization;
using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Services.Printing.Implementations;

namespace PrinudnaNaplata.Tests.Unit;

public class CaseForPrintMapperTests
{
    // The mapper uses decimal.ToString(), which depends on the current culture.
    // Fix it here so the results are the same on every machine and CI agent.
    public CaseForPrintMapperTests() => CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

    private static decimal Num(string s) => decimal.Parse(s, CultureInfo.InvariantCulture);

    // ---------- amounts ----------

    [Fact]
    public void Map_SplitsAdvTarifaIntoNetAndVat()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { AdvTarifa = 121m, PDVStopa = 0.21m });

        Assert.Equal(100m, Num(result.AdvTarifaBezPdv));
        Assert.Equal(21m, Num(result.AdvTarifaPdv));
        Assert.Equal(121m, Num(result.AdvTarifaSaPdv));
    }

    [Fact]
    public void Map_WithoutVatRate_TreatsTheWholeFeeAsNet()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { AdvTarifa = 75m, PDVStopa = null });

        Assert.Equal(75m, Num(result.AdvTarifaBezPdv));
        Assert.Equal(0m, Num(result.AdvTarifaPdv));
    }

    [Fact]
    public void Map_WithoutAdvTarifa_GivesEmptyFeeStrings()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { AdvTarifa = null, PDVStopa = 0.21m });

        Assert.Equal("", result.AdvTarifaBezPdv);
        Assert.Equal("", result.AdvTarifaPdv);
        Assert.Equal("", result.AdvTarifaSaPdv);
    }

    [Fact]
    public void Map_ObjectionAmountsReplaceTheOriginals()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw
        {
            IznosDuga = 500m,
            IznosPoPrigovoru = 100m,
            AdvTarifa = 50m,
            ATPoPrigovoru = 10m,
            SudskeTakse = 20m,
            TaksaPoPrigovoru = 5m
        });

        Assert.Equal(100m, Num(result.IznosDuga));
        Assert.Equal(10m, Num(result.AdvTarifaSaPdv));
        Assert.Equal(5m, Num(result.SudskeTakse));
        Assert.Equal(115m, Num(result.UkupanDug));   // 100 + 10 + 5, not 180 or 615
    }

    [Fact]
    public void Map_UkupanDug_SumsDebtFeeAndCourtFees()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw
        {
            IznosDuga = 563.06m,
            AdvTarifa = 75m,
            SudskeTakse = 21m
        });

        Assert.Equal(659.06m, Num(result.UkupanDug));
    }

    [Fact]
    public void Map_AdvTarifaPredlog_AlwaysUsesTheOriginalFee_EvenWithObjection()
    {
        // Documents current behavior: the "proposal" fee ignores the objection amount
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { AdvTarifa = 75m, ATPoPrigovoru = 10m });

        Assert.Equal(75m, Num(result.AdvTarifaPredlog));
        Assert.Equal(10m, Num(result.AdvTarifaSaPdv));
    }

    // ---------- case number shown as "I/Iv br" ----------

    [Theory]
    [InlineData("PB1", "MAL1", "RES1", "IVB1", "PB1")]
    [InlineData("", "MAL1", "RES1", "IVB1", "MAL1")]
    [InlineData(null, "", "RES1", "IVB1", "RES1")]
    [InlineData(null, null, "", "IVB1", "IVB1")]
    [InlineData(null, null, null, null, "")]
    public void Map_IIvBr_TakesTheFirstNonEmptyInOrder(string? pb, string? mal, string? res, string? ivb, string expected)
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { Pb = pb, MalBroj = mal, ResenjeBroj = res, IVb = ivb });

        Assert.Equal(expected, result.I_Iv_br);
    }

    // ---------- "Dokaz" (proof) text ----------

    [Fact]
    public void Map_Dokaz_StartingWithRa_UsesAccountNumbers()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw
        {
            Dokaz = "Račun",
            BrojeviRacuna = "123-456",
            ZavedenKodPov = "ZK1"
        });

        Assert.Equal("Račun 123-456", result.Dokaz);
    }

    [Fact]
    public void Map_Dokaz_OtherText_UsesCreditorReferenceCode()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw
        {
            Dokaz = "Ugovor br.",
            BrojeviRacuna = "123-456",
            ZavedenKodPov = "ZK1"
        });

        Assert.Equal("Ugovor br. ZK1", result.Dokaz);
    }

    [Fact]
    public void Map_Dokaz_WhenEmpty_FallsBackToKartica()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { Dokaz = "", ZavedenKodPov = "ZK1" });

        Assert.Equal("Kartica br. ZK1", result.Dokaz);
    }

    [Fact]
    public void Map_Dokaz_WithMissingSuffix_HasNoTrailingSpace()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { Dokaz = "Račun", BrojeviRacuna = null });

        Assert.Equal("Račun", result.Dokaz);
    }

    // ---------- text fields ----------

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("Kotor", ", sa prebivalištem Kotor")]
    public void Map_Prebivaliste_GetsPrefixOnlyWhenPresent(string? value, string expected)
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { Prebivaliste = value });

        Assert.Equal(expected, result.Prebivaliste);
    }

    [Theory]
    [InlineData("0101990000000", "1234567", "0101990000000")]
    [InlineData("", "1234567", "1234567")]
    [InlineData(null, null, "")]
    public void Map_JmbgRegBr_UsesJmbgThenRegBr(string? jmbg, string? regBr, string expected)
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { JMBG = jmbg, RegBr = regBr });

        Assert.Equal(expected, result.JMBGRegBr);
    }

    [Fact]
    public void Map_SpisakFirmi_IsEmptyWithoutCompany_AndJoinedWithOne()
    {
        var without = CaseForPrintMapper.Map(new CaseForPrintRaw());
        var with = CaseForPrintMapper.Map(new CaseForPrintRaw
        {
            PreduzeceNaziv = "Firma d.o.o.",
            PreduzeceAdresa = "Ulica 1",
            PreduzecePIB = "12345678"
        });

        Assert.Equal("", without.SpisakFirmi);
        Assert.Equal("Firma d.o.o., Ulica 1, 12345678", with.SpisakFirmi);
    }

    [Fact]
    public void Map_NullTextFields_BecomeEmptyStrings()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw());

        Assert.Equal("", result.BrojPartije);
        Assert.Equal("", result.Ime);
        Assert.Equal("", result.SudNaziv);
        Assert.Equal("", result.Napomena);
    }

    // ---------- dates ----------

    [Fact]
    public void Map_Dates_UseDayMonthYearWithTrailingDot()
    {
        var result = CaseForPrintMapper.Map(new CaseForPrintRaw
        {
            PredatoDana = new DateTime(2013, 3, 18),
            PrimioDana = new DateTime(2013, 5, 17),
            DonetoDana = null
        });

        Assert.Equal("18.03.2013.", result.PredatoDana);
        Assert.Equal("17.05.2013.", result.PrimioDana);
        Assert.Equal("", result.DonetoDana);
    }

    // ---------- culture ----------

    [Fact]
    public void Map_AmountFormatting_DependsOnTheServerCulture()
    {
        // Documents a risk: the same case prints "563.06" or "563,06" depending on the machine's culture.
        // Decide which one the templates need, then set the culture explicitly in the app.
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");

        var result = CaseForPrintMapper.Map(new CaseForPrintRaw { IznosDuga = 563.06m });

        Assert.Equal("563,06", result.IznosDuga);
    }
}