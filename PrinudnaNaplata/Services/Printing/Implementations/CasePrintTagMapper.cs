using PrinudnaNaplata.Models.Dtos.Case;

namespace PrinudnaNaplata.Services.Printing.Implementations
{
    public class CasePrintTagMapper
    {
        public static Dictionary<string, string> ToTagDictionary(CaseForPrintDto dto)
        {
            return new Dictionary<string, string>
            {
                ["##broj_partije##"] = dto.BrojPartije,
                ["##resenje_broj##"] = dto.ResenjeBroj,
                ["##dug_od##"] = dto.DugOd,
                ["##dug_do##"] = dto.DugDo,
                ["##iznos_duga##"] = dto.IznosDuga,
                ["##adv_tarifa_bez_pdv##"] = dto.AdvTarifaBezPdv,
                ["##adv_tarifa_pdv##"] = dto.AdvTarifaPdv,
                ["##adv_tarifa##"] = dto.AdvTarifaSaPdv,
                ["##sudske_takse##"] = dto.SudskeTakse,
                ["##trenutni_dug##"] = dto.TrenutniDug,
                ["##platio_iznos##"] = dto.PlatioIznos,
                ["##predato_dana##"] = dto.PredatoDana,
                ["##doneto_dana##"] = dto.DonetoDana,
                ["##primio_dana##"] = dto.PrimioDana,
                ["##napomena_napomena##"] = dto.Napomena,
                ["##spojen_uibroj##"] = dto.SpojenUIBroj,
                ["##ivb##"] = dto.IVb,
                ["##pb##"] = dto.Pb,
                ["##duznik_ime##"] = dto.Ime,
                ["##ukupan_dug##"] = dto.UkupanDug,
                ["##dug_adv##"] = dto.DugAdv,
                ["##dug_pov##"] = dto.DugPov,
                ["##sud_naziv##"] = dto.SudNaziv,
                ["##jmbg##"] = dto.JMBG,
                ["##reg_br##"] = dto.RegBr,
                ["##duznik_adresa##"] = dto.Adresa,
                ["##duznik_mjesto##"] = dto.Mjesto,
                ["##duznik_prebivaliste##"] = dto.Prebivaliste,
                ["##jmbg_reg_br##"] = dto.JMBGRegBr,
                ["##povjerilac##"] = dto.KlijentNaziv,
                ["##racun_povjerioca##"] = dto.Racun,
                ["##zaveden_kod_pov##"] = dto.ZavedenKodPov,
                ["##osnovni_dug##"] = dto.OsnovniDug,
                ["##adv_tarifa_predlog##"] = dto.AdvTarifaPredlog,
                ["##licni_broj##"] = dto.LicniBroj,
                ["##nekretnina##"] = dto.Nekretnina,
                ["##preduzece_naziv##"] = dto.PreduzeceNaziv,
                ["##preduzece_adresa##"] = dto.PreduzeceAdresa,
                ["##preduzece_pib##"] = dto.PreduzecePIB,
                ["##dokaz##"] = dto.Dokaz,
                ["##pozvati_se_na##"] = dto.PozvatiSeNa,
                ["##vozila##"] = dto.Vozila,
                ["##spisak_firmi##"] = dto.SpisakFirmi,
                ["##odlaganje_do##"] = dto.OdlaganjeDo,
                ["##datum##"] = DateTime.Today.ToString("dd.MM.yyyy"),
                ["##clanovi_domacinstva##"] = "",
                ["##i_iv_br##"] = dto.I_Iv_br,
            };
        }
    }
}
