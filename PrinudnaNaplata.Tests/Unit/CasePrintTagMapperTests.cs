using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Services.Printing.Implementations;

namespace PrinudnaNaplata.Tests.Unit;

public class CasePrintTagMapperTests
{
    [Fact]
    public void ToTagDictionary_MapsDtoValuesToTheirTemplateTags()
    {
        var dto = new CaseForPrintDto
        {
            BrojPartije = "25",
            ResenjeBroj = "1828/13",
            Ime = "Petar Petrovic",
            KlijentNaziv = "Klijent 1",
            SudNaziv = "Osnovni sud Kotor"
        };

        var tags = CasePrintTagMapper.ToTagDictionary(dto);

        Assert.Equal("25", tags["##broj_partije##"]);
        Assert.Equal("1828/13", tags["##resenje_broj##"]);
        Assert.Equal("Petar Petrovic", tags["##duznik_ime##"]);
        Assert.Equal("Klijent 1", tags["##povjerilac##"]);
        Assert.Equal("Osnovni sud Kotor", tags["##sud_naziv##"]);
    }

    [Fact]
    public void ToTagDictionary_SetsTodayAsDatum()
    {
        var tags = CasePrintTagMapper.ToTagDictionary(new CaseForPrintDto());

        Assert.Equal(DateTime.Today.ToString("dd.MM.yyyy"), tags["##datum##"]);
    }

    [Fact]
    public void ToTagDictionary_LeavesHouseholdMembersEmpty()
    {
        // Known gap: the legacy printouts read ClanoviDomacinstva, the new app doesn't fill it yet
        var tags = CasePrintTagMapper.ToTagDictionary(new CaseForPrintDto());

        Assert.Equal("", tags["##clanovi_domacinstva##"]);
    }

    [Fact]
    public void ToTagDictionary_AllTagsUseTheHashFormat()
    {
        var tags = CasePrintTagMapper.ToTagDictionary(new CaseForPrintDto());

        Assert.All(tags.Keys, key =>
        {
            Assert.StartsWith("##", key);
            Assert.EndsWith("##", key);
        });
    }
}