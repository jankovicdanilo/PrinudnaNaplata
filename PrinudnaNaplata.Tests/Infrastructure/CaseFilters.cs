using PrinudnaNaplata.Models.Dtos.Case;

namespace PrinudnaNaplata.Tests.Infrastructure;

/// <summary>
/// CaseFilterDto is a positional record with ~50 required parameters.
/// This builds one with everything unset, so a test only names the filters it cares about.
/// </summary>
public static class CaseFilters
{
    public static CaseFilterDto Create(
        int pageNumber = 1,
        int pageSize = 50,
        string? imeDuznika = null,
        bool? nekretnina = null,
        bool? vozila = null,
        int klijentId = 0)
        => new(
            BrzaPretraga: null, BrojPartije: null, ResenjeBroj: null, ImeDuznika: imeDuznika, SudID: null,
            PredatoDanaOd: null, PredatoDanaDo: null, DonetoDanaOd: null, DonetoDanaDo: null,
            UkupanDug: null, ZavedenKodPov: null, PravnoLice: null, JavnaObjava: null, Odlaganje: null,
            OdlaganjeDo: null, Odbacen: null, Prekinut: null, Odbijen: null, Obustavljen: null,
            PrigovorUsvojen: null, PrigovorOdbijen: null, PrigovorOdbacen: null,
            FakturisanoPovjeriocu: null, FakturisanoPovjeriocuProcenat: null, Prigovor: null,
            Popis: null, Procjena: null, Prodaja: null, NemaPokretneImovine: null, Zakljucena: null,
            Mrtav: null, Poravnanje: null, IzvrsnoResenjeSuda: null, PrvostepenaPresuda: null,
            Zalba: null, DrugostepenaPresuda: null, IzvrsnoDanaOd: null, IzvrsnoDanaDo: null,
            ZakljucakNalog: null, ZakljucakNalogNisuPostupili: null, IzvrsenjePoPresudiResenju: null,
            Uplatio: null, Platio: null, Fakturisati: null, NeFakturisati: null,
            PredlPokrImovina: null, PredlNepokImovina: null, HipotekaKodKatastra: null,
            Nekretnina: nekretnina, Vozila: vozila, Zaposlen: null, Penzioner: null,
            PageNumber: pageNumber, PageSize: pageSize, KlijentID: klijentId, DuznikID: 0);
}