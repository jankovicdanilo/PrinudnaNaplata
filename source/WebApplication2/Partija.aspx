<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Partija.aspx.cs" Inherits="WebApplication2.Partija" %>

<%@ Import Namespace="System.Globalization" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .partijaeditblock input[type=text]
        {
            max-width:100px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Menu ID="Menu1" runat="server" BackColor="#B5C7DE" 
        DynamicHorizontalOffset="2" Font-Names="Verdana" Font-Size="0.8em" 
        ForeColor="#284E98" Orientation="Horizontal" StaticSubMenuIndent="10px" OnMenuItemClick="Menu1_MenuItemClick">
        <DynamicHoverStyle BackColor="#284E98" ForeColor="White" />
        <DynamicMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" />
        <DynamicMenuStyle BackColor="#B5C7DE" />
        <DynamicSelectedStyle BackColor="#507CD1" />
        <Items>
            <asp:MenuItem Text="Osnovni podaci" Value="0"></asp:MenuItem>
            <asp:MenuItem Text="Podaci o dužniku" Value="8"></asp:MenuItem>
            <asp:MenuItem Text="Vezani fajlovi" Value="7"></asp:MenuItem>
        </Items>
        <StaticHoverStyle BackColor="#284E98" ForeColor="White" />
        <StaticMenuItemStyle BorderStyle="Solid" BorderWidth="1px" 
            HorizontalPadding="5px" VerticalPadding="2px" />
        <StaticSelectedStyle BackColor="#284E98" ForeColor="White" />
    </asp:Menu>
    <asp:Label ID="lblError" runat="server" 
        style="font-weight: 700; color: #FF0000" Visible="False"></asp:Label>
    <br />
    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
        <asp:View ID="vOsnovniPodaci" runat="server">
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM [Partija] WHERE [PartijaID] = @PartijaID" 
                SelectCommand="SELECT Partija.PartijaID, Partija.DuznikID, Partija.BrojPartije, Partija.ResenjeBroj, Partija.SudID, Partija.Sud1ID, Partija.DugOd, Partija.DugDo, dbo.dajIznosDugaPartije(@PartijaID, 0)  as IznosDuga, Partija.AdvTarifa, Partija.SudskeTakse, Partija.TrenutniDug, Partija.PlatioIznos, Partija.PredatoDana, Partija.DonetoDana, Partija.PrimioDana, Partija.Napomena, Partija.Platio, Partija.Obustavljen, Partija.Storniran, Partija.Fakturisano, Partija.FakturisanoProcenat, Partija.SpojenUIBroj, Partija.DostavaUredna, Partija.PlatioOsnovniDug, Partija.Prigovor, Partija.IVb, Partija.Pb, Partija.Popis, Partija.Procena, Partija.Prodaja, Partija.Zakljucena, Duznik.Ime, s.KratakNaziv AS SudNaziv, s1.KratakNaziv AS Sud1Naziv, Partija.Odlaganje, Partija.OdlaganjeDo, Partija.Odbacen, Partija.Prekinut, Partija.Odbijen, Partija.MalBroj, Partija.IpvBroj, Partija.RBroj, Partija.IznosPoPrigovoru, Partija.Fakturisati, Partija.FakturisatiSaPDV
                , Partija.NeFakturisati, Partija.StatusFakturisanjaID, Partija.BrojProfakture, Partija.DatumProfakture, Partija.BrojFakture, Partija.DatumFakture, Partija.Hipoteka, Partija.HipotekaDatum, Partija.KlijentID FROM Partija INNER JOIN Duznik ON Partija.DuznikID = Duznik.DuznikID  LEFT OUTER JOIN Sud s ON Partija.SudID = s.SudID  LEFT OUTER JOIN Sud s1 ON Partija.Sud1ID = s1.SudID WHERE (Partija.PartijaID = @PartijaID)" 
                
                
                
                
                UpdateCommand="UPDATE [Partija] SET   [Platio] = @Platio, [Obustavljen] = @Obustavljen, [Storniran] = @Storniran, [Fakturisano] = @Fakturisano, [FakturisanoProcenat] = @FakturisanoProcenat, [SpojenUIBroj] = @SpojenUIBroj, [DostavaUredna] = @DostavaUredna, [Prigovor] = @Prigovor, [IVb] = @IVb, [Pb] = @Pb, [Popis] = @Popis, [Procena] = @Procena, [Prodaja] = @Prodaja, [Zakljucena] = @Zakljucena, Partija.Fakturisati = @Fakturisati, Partija.FakturisatiSaPDV = @FakturisatiSaPDV, Partija.NeFakturisati = @NeFakturisati, Partija.StatusFakturisanjaID = coalesce(@StatusFakturisanjaID, 0), Partija.BrojProfakture = @BrojProfakture, Partija.DatumProfakture = @DatumProfakture, Partija.BrojFakture = @BrojFakture, Partija.DatumFakture = @DatumFakture, Partija.Hipoteka = @Hipoteka, Partija.HipotekaDatum = @HipotekaDatum WHERE [PartijaID] = @PartijaID">
                <DeleteParameters>
                    <asp:Parameter Name="PartijaID" Type="Int64" />
                </DeleteParameters>
                <SelectParameters>
                    <asp:QueryStringParameter Name="PartijaID" QueryStringField="ID" Type="Int64" 
                        DefaultValue="0" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter Name="Platio" Type="Boolean" />
                    <asp:Parameter Name="Obustavljen" Type="Boolean" />
                    <asp:Parameter Name="Storniran" Type="Boolean" />
                    <asp:Parameter Name="Fakturisano" Type="Boolean" />
                    <asp:Parameter Name="FakturisanoProcenat" Type="Decimal" />
                    <asp:Parameter Name="SpojenUIBroj" Type="String" />
                    <asp:Parameter Name="DostavaUredna" Type="Boolean" />
                    <asp:Parameter Name="Prigovor" Type="Boolean" />
                    <asp:Parameter Name="IVb" Type="String" />
                    <asp:Parameter Name="Pb" Type="String" />
                    <asp:Parameter Name="Popis" Type="Boolean" />
                    <asp:Parameter Name="Procena" Type="Boolean" />
                    <asp:Parameter Name="Prodaja" Type="Boolean" />
                    <asp:Parameter Name="Zakljucena" Type="Boolean" />
                    <asp:Parameter Name="Fakturisati" />
                    <asp:Parameter Name="FakturisatiSaPDV" />
                    <asp:Parameter Name="NeFakturisati" />
                    <asp:Parameter Name="StatusFakturisanjaID" />
                    <asp:Parameter Name="BrojProfakture" />
                    <asp:Parameter Name="DatumProfakture" />
                    <asp:Parameter Name="BrojFakture" />
                    <asp:Parameter Name="DatumFakture" />
                    <asp:Parameter Name="PartijaID" Type="Int64" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource21" runat="server" ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" DeleteCommand="DELETE FROM [Partija] WHERE [PartijaID] = @PartijaID" SelectCommand="SELECT Partija.PartijaID, Partija.DuznikID, Partija.BrojPartije, Partija.ResenjeBroj, Partija.SudID, Partija.Sud1ID, Partija.DugOd, Partija.DugDo, IznosDuga, Partija.AdvTarifa, Partija.SudskeTakse, Partija.TrenutniDug, Partija.PlatioIznos, Partija.PredatoDana, Partija.DonetoDana, Partija.PrimioDana, Partija.Napomena, Partija.Platio, Partija.Obustavljen, Partija.Storniran, Partija.Fakturisano, Partija.FakturisanoProcenat, Partija.SpojenUIBroj, Partija.DostavaUredna, Partija.PlatioOsnovniDug, Partija.Prigovor, Partija.IVb, Partija.Pb, Partija.Popis, Partija.Procena, Partija.Prodaja, Partija.Zakljucena, Partija.JavnaObjava, Duznik.Ime, s.KratakNaziv AS SudNaziv, s1.KratakNaziv AS Sud1Naziv, Partija.Odlaganje, Partija.OdlaganjeDo, Partija.Odbacen, Partija.Prekinut, Partija.Odbijen, Partija.MalBroj, Partija.IpvBroj, Partija.RBroj, Partija.IznosPoPrigovoru, Partija.Fakturisati, Partija.FakturisatiSaPDV, Partija.NeFakturisati, Partija.StatusFakturisanjaID, pf.BrojProfakture as BrojProfakture, pf.DatumProfakture as DatumProfakture, f.BrojFakture as BrojFakture, f.Datum as DatumFakture, 
dpf.BrojProfakture as BrojDodatneProfakture, dpf.DatumProfakture as DatumDodatneProfakture, df.BrojFakture as BrojDodatneFakture, df.Datum as DatumDodatneFakture, Partija.PrigovorUsvojen,
Partija.PrigovorOdbijen,
Partija.PrigovorOdbacen,
Partija.TaksaPoPrigovoru,
Partija.ATPoPrigovoru,
Partija.DodatniAT,
Partija.DodatnoFakturisati,
Partija.DodatnaProfakturaID,
Partija.DodatnaFakturaID,
Partija.PredlPokrImovina,
Partija.PredlPokrImPredDana,
Partija.PredlPokrImDonDana,
Partija.PredlNepokImovina,
Partija.PredlNepImPredDana,
Partija.PredlNepImDonDana,
Partija.IzvrsnoResenjeSuda,
Partija.IzvrsnoResenjeDatum,
Partija.Poravnanje,
Partija.PoravnanjeDatum,
Partija.PrvostepenaPresuda,
Partija.PrvostepenaPresudaDatum,
Partija.Zalba,
Partija.DrugostepenaPresuda,
Partija.DrugostepenaPresudaDatum,
Partija.IzvrsnoDana,
Partija.Uplatio,
Partija.NemaPokretneImovine,
Partija.ZakljucakNalog,
Partija.ZakljucakNalogNisuPostupili, Partija.Mrtav, Partija.IzvrsenjePoPresudi,
IznosDuga AS OsnovniDug,
case when coalesce(Duznik.Nekretnina, '') = '' then 0 else 1 end as ImaNekretninu,
case when coalesce(Duznik.Vozila, '') = '' then 0 else 1 end as ImaVozilo,
case when coalesce(Duznik.PreduzeceID, 0) = 0 then 0 else 1 end as Zaposlen,
case when coalesce(Duznik.LicniBroj, 0) = 0 then 0 else 1 end as Penzioner,
[dbo].[dajIznosDugaPartije](Partija.PartijaID, 0) as DugTotal,
Duznik.Adresa as AdresaP,
Duznik.Prebivaliste as PrebivalisteP,
Partija.Hipoteka,
Partija.HipotekaDatum
 FROM Partija INNER JOIN Duznik ON Partija.DuznikID = Duznik.DuznikID  LEFT OUTER JOIN Sud s ON Partija.SudID = s.SudID  LEFT OUTER JOIN Sud s1 ON Partija.Sud1ID = s1.SudID
LEFT OUTER JOIN Faktura f on Partija.FakturaID = f.FakturaID
LEFT OUTER JOIN Faktura pf on Partija.ProfakturaID = pf.FakturaID
LEFT OUTER JOIN Faktura df on Partija.DodatnaFakturaID = df.FakturaID
LEFT OUTER JOIN Faktura dpf on Partija.DodatnaProfakturaID = dpf.FakturaID
 WHERE (Partija.PartijaID = @PartijaID)
" UpdateCommand="[UpdatePartija] 
   @PartijaID
  ,@BrojPartije
  ,@ResenjeBroj
  ,@IVb
  ,@Pb
  ,@MalBroj
  ,@DugOd
  ,@DugDo
  ,@OsnovniDug
  ,@IznosPoPrigovoru
  ,@AdvTarifa
  ,@SudskeTakse
  ,@PredatoDana
  ,@DonetoDana
  ,@Napomena
  ,@Odlaganje
  ,@OdlaganjeDo
  ,@Odbacen
  ,@Prekinut
  ,@Odbijen
  ,@Obustavljen
  ,@Fakturisano
  ,@FakturisanoProcenat
  ,@Prigovor
  ,@Popis
  ,@Procena
  ,@Prodaja
  ,@Zakljucena
  ,@Fakturisati
  ,@NeFakturisati
  ,@BrojProfakture
  ,@DatumProfakture
  ,@BrojFakture
  ,@DatumFakture
  ,@SudID
  ,@Sud1ID
  ,@PrigovorUsvojen
  ,@PrigovorOdbijen
  ,@PrigovorOdbacen
  ,@TaksaPoPrigovoru
  ,@ATPoPrigovoru
,@DodatniAT
,@DodatnoFakturisati
,@PredlPokrImovina
,@PredlPokrImPredDana
,@PredlPokrImDonDana
,@PredlNepokImovina
,@PredlNepImPredDana
,@PredlNepImDonDana
,@IzvrsnoResenjeSuda
,@IzvrsnoResenjeDatum
,@Poravnanje
,@PoravnanjeDatum
,@PrvostepenaPresuda
,@PrvostepenaPresudaDatum
,@Zalba
,@DrugostepenaPresuda
,@DrugostepenaPresudaDatum
  ,@IzvrsnoDana
  ,@Uplatio
  ,@NemaPokretneImovine
  ,@ZakljucakNalog
  ,@ZakljucakNalogNisuPostupili
  ,@Mrtav
  ,@IzvrsenjePoPresudi
  ,@JavnaObjava
  ,@AdresaP
  ,@PrebivalisteP
  ,@Hipoteka
  ,@HipotekaDatum">
                <DeleteParameters>
                    <asp:Parameter Name="PartijaID" Type="Int64" />
                </DeleteParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="PartijaID" QueryStringField="ID" Type="Int64" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter Name="PartijaID" Type="Int64" />
                    <asp:Parameter Name="BrojPartije" />
                    <asp:Parameter Name="ResenjeBroj" />
                    <asp:Parameter Name="IVb" Type="String" />
                    <asp:Parameter Name="Pb" Type="String" />
                    <asp:Parameter Name="MalBroj" />
                    <asp:Parameter Name="DugOd" type="DateTime" />
                    <asp:Parameter Name="DugDo" type="DateTime" />
                    <asp:Parameter Name="OsnovniDug"  type="Decimal" ConvertEmptyStringToNull="true" />
                    <asp:Parameter Name="IznosPoPrigovoru"  type="Decimal" ConvertEmptyStringToNull="true"  />
                    <asp:Parameter Name="AdvTarifa"  type="Decimal" ConvertEmptyStringToNull="true"  />
                    <asp:Parameter Name="SudskeTakse"  type="Decimal" ConvertEmptyStringToNull="true" />
                    <asp:Parameter Name="PredatoDana" type="DateTime" />
                    <asp:Parameter Name="DonetoDana" type="DateTime" />
                    <asp:Parameter Name="Napomena" />
                    <asp:Parameter Name="Odlaganje" />
                    <asp:Parameter Name="OdlaganjeDo" type="DateTime" />
                    <asp:Parameter Name="Odbacen" />
                    <asp:Parameter Name="Prekinut" />
                    <asp:Parameter Name="Odbijen" />
                    <asp:Parameter Name="Obustavljen" Type="Boolean" />
                    <asp:Parameter Name="Fakturisano" Type="Boolean" />
                    <asp:Parameter Name="FakturisanoProcenat"  type="Decimal" ConvertEmptyStringToNull="true"  />
                    <asp:Parameter Name="Prigovor" Type="Boolean" />
                    <asp:Parameter Name="Popis" Type="Boolean" />
                    <asp:Parameter Name="Procena" Type="Boolean" />
                    <asp:Parameter Name="Prodaja" Type="Boolean" />
                    <asp:Parameter Name="Zakljucena" Type="Boolean" />
                    <asp:Parameter Name="Fakturisati" Type="Boolean"/>
                    <asp:Parameter Name="NeFakturisati" Type="Boolean"/>
                    <asp:Parameter Name="BrojProfakture" />
                    <asp:Parameter Name="DatumProfakture" Type="DateTime" />
                    <asp:Parameter Name="BrojFakture" />
                    <asp:Parameter Name="DatumFakture" Type="DateTime" />
                    <asp:Parameter Name="SudID" />
                    <asp:Parameter Name="Sud1ID" />
                    <asp:Parameter Name="PrigovorUsvojen" Type="Boolean"/>
                    <asp:Parameter Name="PrigovorOdbijen" Type="Boolean"/>
                    <asp:Parameter Name="PrigovorOdbacen" Type="Boolean"/>
                    <asp:Parameter Name="TaksaPoPrigovoru" type="Decimal" ConvertEmptyStringToNull="true" />
                    <asp:Parameter Name="ATPoPrigovoru" type="Decimal"  ConvertEmptyStringToNull="true"/>
                    <asp:Parameter Name="DodatniAT" type="Decimal" ConvertEmptyStringToNull="true" />
                    <asp:Parameter Name="DodatnoFakturisati" />
                    <asp:Parameter Name="PredlPokrImovina" />
                    <asp:Parameter Name="PredlPokrImPredDana" type="DateTime"  />
                    <asp:Parameter Name="PredlPokrImDonDana" type="DateTime"  />
                    <asp:Parameter Name="PredlNepokImovina" />
                    <asp:Parameter Name="PredlNepImPredDana" type="DateTime"  />
                    <asp:Parameter Name="PredlNepImDonDana" type="DateTime"  />
                    <asp:Parameter Name="IzvrsnoResenjeSuda" />
                    <asp:Parameter Name="IzvrsnoResenjeDatum" type="DateTime"  />
                    <asp:Parameter Name="Poravnanje" type="Boolean" />
                    <asp:Parameter Name="PoravnanjeDatum"  type="DateTime" />
                    <asp:Parameter Name="PrvostepenaPresuda" />
                    <asp:Parameter Name="PrvostepenaPresudaDatum" type="DateTime"  />
                    <asp:Parameter Name="Zalba" />
                    <asp:Parameter Name="DrugostepenaPresuda" />
                    <asp:Parameter Name="DrugostepenaPresudaDatum" type="DateTime"  />
                    <asp:Parameter Name="IzvrsnoDana" Type="DateTime" />
                    <asp:Parameter Name="Uplatio"  type="Decimal" ConvertEmptyStringToNull="true" />
                    <asp:Parameter Name="NemaPokretneImovine" Type="Boolean"/>
                    <asp:Parameter Name="ZakljucakNalog" Type="Boolean"/>
                    <asp:Parameter Name="ZakljucakNalogNisuPostupili" Type="Boolean"/>
                    <asp:Parameter Name="Mrtav" Type="Boolean"/>
                    <asp:Parameter Name="IzvrsenjePoPresudi" Type="Boolean"/>
                    <asp:Parameter Name="JavnaObjava" Type="Boolean"/>
                    <asp:Parameter Name="AdresaP" />
                    <asp:Parameter Name="PrebivalisteP" />
                    <asp:Parameter Name="Hipoteka" Type="Boolean"/>
                    <asp:Parameter Name="HipotekaDatum"  type="DateTime" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource19" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM [Partija] WHERE [PartijaID] = @PartijaID" 
                InsertCommand="INSERT INTO [Partija] ([DuznikID], [BrojPartije], [ResenjeBroj], [SudID],[Sud1ID], [DugOd], [DugDo], [IznosDuga], [AdvTarifa], [SudskeTakse], [TrenutniDug], [PlatioIznos], [PredatoDana], [DonetoDana], [PrimioDana], [Napomena], [Platio], [Obustavljen], [Storniran], [Fakturisano], [FakturisanoProcenat], [SpojenUIBroj], [DostavaUredna], [PlatioOsnovniDug], [Prigovor], [IVb], [Pb], [Popis], [Procena], [Prodaja], [Zakljucena]) VALUES (@DuznikID, @BrojPartije, @ResenjeBroj, @SudID,@Sud1ID, @DugOd, @DugDo, @IznosDuga, @AdvTarifa, @SudskeTakse, @TrenutniDug, @PlatioIznos, @PredatoDana, @DonetoDana, @PrimioDana, @Napomena, @Platio, @Obustavljen, @Storniran, @Fakturisano, @FakturisanoProcenat, @SpojenUIBroj, @DostavaUredna, @PlatioOsnovniDug, @Prigovor, @IVb, @Pb, @Popis, @Procena, @Prodaja, @Zakljucena)" 
                SelectCommand="SELECT Partija.PartijaID, Partija.DuznikID, Partija.BrojPartije, Partija.ResenjeBroj, Partija.SudID, Partija.Sud1ID, Partija.DugOd, Partija.DugDo, dbo.dajIznosDugaPartije(@PartijaID, 0)  as IznosDuga, Partija.AdvTarifa, Partija.SudskeTakse, Partija.TrenutniDug, Partija.PlatioIznos, Partija.PredatoDana, Partija.DonetoDana, Partija.PrimioDana, Partija.Napomena, Partija.Platio, Partija.Obustavljen, Partija.Storniran, Partija.Fakturisano, Partija.FakturisanoProcenat, Partija.SpojenUIBroj, Partija.DostavaUredna, Partija.PlatioOsnovniDug, Partija.Prigovor, Partija.IVb, Partija.Pb, Partija.Popis, Partija.Procena, Partija.Prodaja, Partija.Zakljucena, Duznik.Ime, s.KratakNaziv AS SudNaziv, s1.KratakNaziv  AS Sud1Naziv , Partija.Odlaganje, Partija.OdlaganjeDo, Partija.Odbacen, Partija.Prekinut, Partija.Odbijen, Partija.MalBroj, Partija.IpvBroj, Partija.RBroj, Partija.IznosPoPrigovoru, Partija.Fakturisati, Partija.FakturisatiSaPDV, Partija.NeFakturisati, Partija.StatusFakturisanjaID, Partija.BrojProfakture, Partija.DatumProfakture, Partija.BrojFakture, Partija.DatumFakture FROM Partija INNER JOIN Duznik ON Partija.DuznikID = Duznik.DuznikID  LEFT OUTER JOIN Sud s ON Partija.SudID = s.SudID  LEFT OUTER JOIN Sud s1 ON Partija.Sud1ID = s1.SudID WHERE (Partija.PartijaID = @PartijaID)" 
                
                UpdateCommand="UPDATE [Partija] SET  [BrojPartije] = @BrojPartije, [ResenjeBroj] = @ResenjeBroj, [SudID] = @SudID, [Sud1ID] = @Sud1ID, [DugOd] = @DugOd, [DugDo] = @DugDo, [IznosDuga] = @IznosDuga, [AdvTarifa] = @AdvTarifa, [SudskeTakse] = @SudskeTakse, [TrenutniDug] = @TrenutniDug, [PlatioIznos] = @PlatioIznos, [PredatoDana] = @PredatoDana, [DonetoDana] = @DonetoDana, [PrimioDana] = @PrimioDana, [Napomena] = @Napomena, Partija.Odlaganje = @Odlaganje, Partija.OdlaganjeDo = @OdlaganjeDo, Partija.Odbacen = @Odbacen, Partija.Prekinut = @Prekinut, Partija.Odbijen = @Odbijen, Partija.MalBroj = @MalBroj, Partija.IpvBroj = @IpvBroj, Partija.RBroj = @RBroj, Partija.IznosPoPrigovoru = @IznosPoPrigovoru WHERE [PartijaID] = @PartijaID">
                <DeleteParameters>
                    <asp:Parameter Name="PartijaID" Type="Int64" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="DuznikID" Type="Int64" />
                    <asp:Parameter Name="BrojPartije" Type="String" />
                    <asp:Parameter Name="ResenjeBroj" Type="String" />
                    <asp:Parameter Name="SudID" Type="Int64" />
                    <asp:Parameter Name="Sud1ID" />
                    <asp:Parameter DbType="DateTime" Name="DugOd" />
                    <asp:Parameter DbType="DateTime" Name="DugDo" />
                    <asp:Parameter Name="IznosDuga" Type="Decimal" />
                    <asp:Parameter Name="AdvTarifa" Type="Decimal" />
                    <asp:Parameter Name="SudskeTakse" Type="Decimal" />
                    <asp:Parameter Name="TrenutniDug" Type="Decimal" />
                    <asp:Parameter Name="PlatioIznos" Type="Decimal" />
                    <asp:Parameter DbType="DateTime" Name="PredatoDana" />
                    <asp:Parameter DbType="DateTime" Name="DonetoDana" />
                    <asp:Parameter DbType="DateTime" Name="PrimioDana" />
                    <asp:Parameter Name="Napomena" Type="String" />
                    <asp:Parameter Name="Platio" Type="Boolean" />
                    <asp:Parameter Name="Obustavljen" Type="Boolean" />
                    <asp:Parameter Name="Storniran" Type="Boolean" />
                    <asp:Parameter Name="Fakturisano" Type="Boolean" />
                    <asp:Parameter Name="FakturisanoProcenat" Type="Decimal" />
                    <asp:Parameter Name="SpojenUIBroj" Type="String" />
                    <asp:Parameter Name="DostavaUredna" Type="Boolean" />
                    <asp:Parameter Name="PlatioOsnovniDug" Type="Boolean" />
                    <asp:Parameter Name="Prigovor" Type="Boolean" />
                    <asp:Parameter Name="IVb" Type="String" />
                    <asp:Parameter Name="Pb" Type="String" />
                    <asp:Parameter Name="Popis" Type="Boolean" />
                    <asp:Parameter Name="Procena" Type="Boolean" />
                    <asp:Parameter Name="Prodaja" Type="Boolean" />
                    <asp:Parameter Name="Zakljucena" Type="Boolean" />
                </InsertParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="PartijaID" 
                        QueryStringField="ID" Type="Int64" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter Name="BrojPartije" Type="String" />
                    <asp:Parameter Name="ResenjeBroj" Type="String" />
                    <asp:Parameter Name="SudID" Type="Int64" />
                    <asp:Parameter Name="Sud1ID" />
                    <asp:Parameter DbType="DateTime" Name="DugOd" />
                    <asp:Parameter DbType="DateTime" Name="DugDo" />
                    <asp:Parameter Name="IznosDuga" Type="Decimal" />
                    <asp:Parameter Name="AdvTarifa" Type="Decimal" />
                    <asp:Parameter Name="SudskeTakse" Type="Decimal" />
                    <asp:Parameter Name="TrenutniDug" Type="Decimal" />
                    <asp:Parameter Name="PlatioIznos" Type="Decimal" />
                    <asp:Parameter DbType="DateTime" Name="PredatoDana" />
                    <asp:Parameter DbType="DateTime" Name="DonetoDana" />
                    <asp:Parameter DbType="DateTime" Name="PrimioDana" />
                    <asp:Parameter Name="Napomena" Type="String" />
                    <asp:Parameter Name="Odlaganje" />
                    <asp:Parameter Name="OdlaganjeDo" />
                    <asp:Parameter Name="Odbacen" />
                    <asp:Parameter Name="Prekinut" />
                    <asp:Parameter Name="Odbijen" />
                    <asp:Parameter Name="MalBroj" />
                    <asp:Parameter Name="IpvBroj" />
                    <asp:Parameter Name="RBroj" />
                    <asp:Parameter Name="IznosPoPrigovoru" Type="Decimal" />
                    <asp:Parameter Name="PartijaID" Type="Int64" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource20" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DataSourceMode="DataReader" SelectCommand="PartijaZaStampu" 
                SelectCommandType="StoredProcedure">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="PartijaID" 
                        QueryStringField="ID" Type="Int64" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource22" runat="server" ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" DataSourceMode="DataReader" SelectCommand="DajDuznikePartije" SelectCommandType="StoredProcedure">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="PartijaID" QueryStringField="ID" Type="Int64" />
                </SelectParameters>
            </asp:SqlDataSource>
            
            Štampaj templejt:
            <asp:DropDownList ID="cmbTemplate" runat="server">
                <asp:ListItem Enabled="False" Value="0">(Trenutno nema aktivnih templejta)</asp:ListItem>
            </asp:DropDownList>
            &nbsp;<asp:Button ID="cmdStampajTemplejt0" runat="server" Text="Aut. templ." OnClick="cmdStampajTemplejt0_Click" />
            <asp:Button ID="cmdStampajTemplejt" runat="server" Text="Štampaj" OnClick="cmdStampajTemplejt_Click" />
            <asp:FormView ID="FormView1" runat="server" DataKeyNames="PartijaID" DataSourceID="SqlDataSource21" Width="100%" DefaultMode='Edit'>
                <EditItemTemplate>  
                            <div style="display: block;">
                            <div style="width: 100%; display: inline-block; vertical-align: top;">
                                <table style="width: 100%;">
                                    <tr style="width: 100%;">
                                        <td colspan="2" style="width:100%;"><asp:TextBox ID="ImeTextBox" style="width:100%;" runat="server" Text='<%# Bind("Ime") %>' /></td>
                                    </tr>
                                    <tr style="width: 100%;">
                                        <td colspan="2" style="width:100%;"><asp:TextBox ID="NapomenaTextBox" style="width:100%;" runat="server" Text='<%# Bind("Napomena") %>' /></td>
                                    </tr>
                                    <tr style="width: 100%;">
                                        <td style="width:50%;">
                                            Adresa:
                                            <asp:TextBox ID="AdresaPTextBox" style="width:80%;" runat="server" Text='<%# Bind("AdresaP") %>' />
                                        </td>
                                        <td style="width:50%;">
                                            Prebivalište:
                                            <asp:TextBox ID="PrebivalistePTextBox" style="width:80%;" runat="server" Text='<%# Bind("PrebivalisteP") %>' />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            </div>

                            <div style="display: block;">
                            <div style="width: 24%; display: inline-block; vertical-align: top; border-right: dashed 1px #555;"  class="partijaeditblock">
                                <asp:SqlDataSource ID="SudDropdownSqlDataSource" runat="server" ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT [SudID], [KratakNaziv] FROM [Sud] UNION ALL SELECT null, null ORDER BY KratakNaziv"></asp:SqlDataSource>
                                <table>
                                    <tr>
                                        <td colspan="2">Broj partije:</td>
                                        <td colspan="2">
                                            <asp:TextBox ID="BrojPartijeTextBox" runat="server" Text='<%# Bind("BrojPartije") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Ibr:</td>
                                        <td colspan="2">
                                            <asp:TextBox ID="ResenjeBrojTextBox" runat="server" Text='<%# Bind("ResenjeBroj") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Iv b.</td>
                                        <td colspan="2">
                                            <asp:TextBox ID="IVbTextBox" runat="server" Text='<%# Bind("IVb") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Pb.</td>
                                        <td colspan="2">
                                            <asp:TextBox ID="PbTextBox" runat="server" Text='<%# Bind("Pb") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Mal.br:</td>
                                        <td colspan="2">
                                            <asp:TextBox ID="MalBrojTextBox" runat="server" Text='<%# Bind("MalBroj") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Izvršni organ:</td>
                                        <td colspan="2">
                                            <asp:DropDownList ID="SudDropdownList" runat="server" DataSourceID="SudDropdownSqlDataSource" Width="160px"
                                                SelectedValue='<%# Bind("SudID")%>' DataTextField="KratakNaziv" DataValueField="SudID"></asp:DropDownList>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Organ nadležan za<br />parnični postupak:</td>
                                        <td colspan="2">
                                            <asp:DropDownList ID="Sud1DropdownList" runat="server" DataSourceID="SudDropdownSqlDataSource" Width="160px"
                                                SelectedValue='<%# Bind("Sud1ID")%>' DataTextField="KratakNaziv" DataValueField="SudID"></asp:DropDownList>
                                            <br /><a href='NoviSud.aspx?PartijaID=<%= "" + Request.QueryString["ID"]%>'>Dodaj novi...</a>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Dug od</td>
                                        <td colspan="2">
                                            <asp:TextBox ID="DugOdTextBox" CssClass="datefield" runat="server" Text='<%# Bind("DugOd", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Dug do</td>
                                        <td colspan="2">
                                            <asp:TextBox ID="DugDoTextBox" CssClass="datefield" runat="server" Text='<%# Bind("DugDo", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Predato dana:</td>
                                        <td colspan="2"><asp:TextBox ID="PredatoDanaTextBox" CssClass="datefield" runat="server" Text='<%# Bind("PredatoDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Donijeto dana:</td>
                                        <td colspan="2"><asp:TextBox ID="DonetoDanaTextBox" CssClass="datefield" runat="server" Text='<%# Bind("DonetoDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Osn. dug:</td><td><asp:TextBox width="70" ID="OsnovniDugTextBox" runat="server" Text='<%# Bind("OsnovniDug")%>' /></td>
                                        <td>Po prig.:</td><td><asp:TextBox width="70" ID="IznosPoPrigovoruTextBox" runat="server" Text='<%# Bind("IznosPoPrigovoru") %>' /></td>
                                        
                                    </tr>
                                    <tr>
                                        <td>Adv.tar.:</td><td><asp:TextBox width="70" ID="AdvTarifaTextBox" runat="server" Text='<%# Bind("AdvTarifa") %>' /></td>
                                        <td>Po prig.:</td><td><asp:TextBox width="70" ID="ATPoPrigovoruTextBox" runat="server" Text='<%# Bind("ATPoPrigovoru")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>T. izvr.:</td><td><asp:TextBox width="70" ID="SudskeTakseTextBox" runat="server" Text='<%# Bind("SudskeTakse") %>' /></td>
                                        <td>Po prig.:</td><td><asp:TextBox width="70" ID="TaksaPoPrigovoruTextBox" runat="server" Text='<%# Bind("TaksaPoPrigovoru")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td  colspan="2">Dodatni AT:</td>
                                        <td colspan="2"><asp:TextBox width="70" ID="DodatniAT" runat="server" Text='<%# Bind("DodatniAT") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Ukupno dug:</td>
                                        <td colspan="2">
                                            <asp:TextBox ID="DugTotalTextBox" runat="server" Text='<%# Bind("DugTotal", "{0:f2}") %>' Enabled ="false" /></td>
                                    </tr>
                                </table>
                            </div>
                            <div style="width: 24%; display: inline-block; vertical-align: top;border-right: dashed 1px #555;"  class="partijaeditblock">
                                <table>
                                    <tr>
                                        <td>Javna objava</td>
                                        <td><asp:CheckBox ID="JavnaObjava" runat="server" Checked='<%# Bind("JavnaObjava") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Odlaganje:</td>
                                        <td><asp:CheckBox ID="OdlaganjeCheckBox" runat="server" Checked='<%# Bind("Odlaganje") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Odlaganje do:</td>
                                        <td><asp:TextBox ID="OdlaganjeDoTextBox" CssClass="datefield" runat="server" Text='<%# Bind("OdlaganjeDo", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Predlog Odbačen:</td>
                                        <td><asp:CheckBox ID="OdbacenCheckBox" runat="server" Checked='<%# Bind("Odbacen") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Predlog odbijen:</td>
                                        <td><asp:CheckBox ID="OdbijenCheckBox" runat="server" Checked='<%# Bind("Odbijen") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Prekinut:</td>
                                        <td><asp:CheckBox ID="PrekinutCheckBox" runat="server" Checked='<%# Bind("Prekinut") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Obustavljen</td>
                                        <td><asp:CheckBox ID="ObustavljenCheckBox" runat="server" Checked='<%# Bind("Obustavljen") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Prigovor:</td>
                                        <td><asp:CheckBox ID="PrigovorCheckBox" runat="server" Checked='<%# Bind("Prigovor") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Prigovor usvojen:</td>
                                        <td><asp:CheckBox ID="PrigovorUsvojenCheckBox" runat="server" Checked='<%# Bind("PrigovorUsvojen")%>'/></td>
                                    </tr>
                                    <tr>
                                        <td>Prigovor odbijen:</td>
                                        <td><asp:CheckBox ID="PrigovorOdbijenCheckBox" runat="server" Checked='<%# Bind("PrigovorOdbijen")%>'/></td>
                                    </tr>
                                    <tr>
                                        <td>Prigovor odbačen:</td>
                                        <td><asp:CheckBox ID="PrigovorOdbacenTextBox" runat="server" Checked='<%# Bind("PrigovorOdbacen")%>'/></td>
                                    </tr>

                                    <tr>
                                        <td>Fakturisano povjeriocu:</td>
                                        <td><asp:CheckBox ID="FakturisanoCheckBox" runat="server" Checked='<%# Bind("Fakturisano") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Fakturisano povjeriocu %:</td>
                                        <td><asp:TextBox ID="FakturisanoProcenatTextBox" runat="server" Text='<%# Bind("FakturisanoProcenat") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Popis:</td>
                                        <td><asp:CheckBox ID="PopisCheckBox" runat="server" Checked='<%# Bind("Popis") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Procjena:</td>
                                        <td><asp:CheckBox ID="ProcenaCheckBox" runat="server" Checked='<%# Bind("Procena") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Prodaja:</td>
                                        <td><asp:CheckBox ID="ProdajaCheckBox" runat="server" Checked='<%# Bind("Prodaja") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Nema pokretne imovine:</td>
                                        <td><asp:CheckBox ID="NemaPokretneImovineCheckBox" runat="server" Checked='<%# Bind("NemaPokretneImovine")%>'/></td>
                                    </tr>
                                    <tr>
                                        <td>Zakljucena:</td>
                                        <td><asp:CheckBox ID="ZakljucenaCheckBox" runat="server" Checked='<%# Bind("Zakljucena") %>' /></td>
                                    </tr>
                                </table>
                            </div>
                            <div style="width: 24.5%; display: inline-block; vertical-align: top; border-right: dashed 1px #555;" class="partijaeditblock" >
                                <table>
                                    <tr>
                                        <td>Mrtav:</td>
                                        <td><asp:CheckBox ID="MrtavCheckBox" runat="server" Checked='<%# Bind("Mrtav")%>'/></td>
                                    </tr>
                                    <tr>
                                        <td>Poravnanje:</td>
                                        <td><asp:CheckBox ID="PoravnanjeCheckBox" runat="server" Checked='<%# Bind("Poravnanje")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Izvršno rešenje suda:</td>
                                        <td><asp:CheckBox ID="IzvrsnoResenjeSudaCheckBox" runat="server" Checked='<%# Bind("IzvrsnoResenjeSuda")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Izvršno dana:</td>
                                        <td><asp:TextBox ID="IzvrsnoResenjeDatum" CssClass="datefield" runat="server" Text='<%# Bind("IzvrsnoResenjeDatum", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Prvostepena presuda:</td>
                                        <td><asp:CheckBox ID="PrvostepenaPresudaCheckBox" runat="server" Checked='<%# Bind("PrvostepenaPresuda")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Donijeta dana:</td>
                                        <td><asp:TextBox ID="PrvostepenaPresudaDatum" CssClass="datefield" runat="server" Text='<%# Bind("PrvostepenaPresudaDatum", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Žalba:</td>
                                        <td><asp:CheckBox ID="ZalbaCheckBox" runat="server" Checked='<%# Bind("Zalba")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Drugostepena presuda:</td>
                                        <td><asp:CheckBox ID="DrugostepenaPresudaCheckBox" runat="server" Checked='<%# Bind("DrugostepenaPresuda")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Donijeta dana:</td>
                                        <td><asp:TextBox ID="DrugostepenaPresudaDatum" CssClass="datefield" runat="server" Text='<%# Bind("DrugostepenaPresudaDatum", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Izvršno dana:</td>
                                        <td><asp:TextBox ID="IzvrsnoDanaTextBox" CssClass="datefield" runat="server" Text='<%# Bind("IzvrsnoDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Zaključak/nalog:</td>
                                        <td><asp:CheckBox ID="ZakljucakNalogCheckBox" runat="server" Checked='<%# Bind("ZakljucakNalog")%>'/></td>
                                    </tr>
                                    <tr>
                                        <td>Nisu postupili po zaključku/nalogu:</td>
                                        <td><asp:CheckBox ID="ZakljucakNalogNisuPostupiliCheckBox" runat="server" Checked='<%# Bind("ZakljucakNalogNisuPostupili")%>'/></td>
                                    </tr>
                                    <tr>
                                        <td>Izvršenje po presudi/rješenju:</td>
                                        <td><asp:CheckBox ID="IzvrsenjePoPresudiCheckBox" runat="server" Checked='<%# Bind("IzvrsenjePoPresudi")%>'/></td>
                                    </tr>
                                    <tr>
                                        <td>Uplatio:</td>
                                        <td><asp:TextBox ID="UplatioTextBox" runat="server" text='<%# Bind("Uplatio")%>'/></td>
                                    </tr>

                                    <tr>
                                        <td>Nekretnina:</td>
                                        <td><asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Eval("ImaNekretninu").ToString().Equals("1") %>' Enabled="false" /></td>
                                    </tr>
                                    <tr>
                                        <td>Vozilo:</td>
                                        <td><asp:CheckBox ID="CheckBox2" runat="server" Checked='<%# Eval("ImaVozilo").ToString().Equals("1") %>' Enabled="false" /></td>
                                    </tr>
                                    <tr>
                                        <td>Zaposlen:</td>
                                        <td><asp:CheckBox ID="CheckBox3" runat="server" Checked='<%# Eval("Zaposlen").ToString().Equals("1")%>' Enabled="false" /></td>
                                    </tr>
                                    <tr>
                                        <td>Penzioner:</td>
                                        <td><asp:CheckBox ID="CheckBox4" runat="server" Checked='<%# Eval("Penzioner").ToString().Equals("1") %>' Enabled="false" /></td>
                                    </tr>
                                </table>
                            </div>
                            <div style="width: 24.5%; display: inline-block; vertical-align: top;"  class="partijaeditblock">
                                <table>
                                    <tr>
                                        <td colspan="3">Promjena sredstva izvršenja predložena na:</td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Pokretnoj imovini</td>
                                        <td><asp:CheckBox ID="PredlPokrImovinaCheckBox" runat="server" Checked='<%# Bind("PredlPokrImovina") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Predato dana:</td>
                                        <td><asp:TextBox ID="PredlPokrImPredDana" CssClass="datefield" runat="server" Text='<%# Bind("PredlPokrImPredDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Donijeto dana:</td>
                                        <td><asp:TextBox ID="PredlPokrImDonDana" CssClass="datefield" runat="server" Text='<%# Bind("PredlPokrImDonDana", "{0:d}")%>' /></td>
                                    </tr>

                                    <tr>
                                        <td colspan="2">Nepokretnoj imovini</td>
                                        <td><asp:CheckBox ID="PredlNepokImovinaCheckBox" runat="server" Checked='<%# Bind("PredlNepokImovina") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Predato dana:</td>
                                        <td><asp:TextBox ID="PredlNepImPredDana" CssClass="datefield" runat="server" Text='<%# Bind("PredlNepImPredDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Donijeto dana:</td>
                                        <td><asp:TextBox ID="PredlNepImDonDana" CssClass="datefield" runat="server" Text='<%# Bind("PredlNepImDonDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Hipoteka u katastru:</td>
                                        <td><asp:CheckBox ID="HipotekaCheckBox" runat="server" Checked='<%# Bind("Hipoteka") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Datum hipoteke:</td>
                                        <td><asp:TextBox ID="HipotekaDatum" CssClass="datefield" runat="server" Text='<%# Bind("HipotekaDatum", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Fakturisati:</td>
                                        <td><asp:CheckBox ID="FakturisatiCheckBox" runat="server" Checked='<%# Bind("Fakturisati") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Ne fakturisati:</td>
                                        <td><asp:CheckBox ID="NeFakturisatiCheckBox" runat="server" Checked='<%# Bind("NeFakturisati") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Dodatno fakturisati:</td>
                                        <td><asp:CheckBox ID="DodatnoFakturisatiCheckBox" runat="server" Checked='<%# Bind("DodatnoFakturisati") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Broj profakture:</td>
                                        <td><asp:Label ID="BrojProfaktureLabel" runat="server" Text='<%# Bind("BrojProfakture") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Datum profakture:</td>
                                        <td><asp:Label ID="DatumProfaktureLabel"  runat="server" Text='<%# Bind("DatumProfakture", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Broj fakture:</td>
                                        <td><asp:Label ID="BrojFaktureLabel" runat="server" Text='<%# Bind("BrojFakture") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Datum fakture:</td>
                                        <td><asp:Label ID="DatumFaktureLabel"  runat="server" Text='<%# Bind("DatumFakture", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Broj dodatne profakture:</td>
                                        <td><asp:Label ID="Label7" runat="server" Text='<%# Bind("BrojDodatneProfakture") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Datum dodatne profakture:</td>
                                        <td><asp:Label ID="Label8" runat="server" Text='<%# Bind("DatumDodatneProfakture", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Broj dodatne fakture:</td>
                                        <td><asp:Label ID="Label9" runat="server" Text='<%# Bind("BrojDodatneFakture") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Datum dodatne fakture:</td>
                                        <td><asp:Label ID="Label10" runat="server" Text='<%# Bind("DatumDodatneFakture", "{0:d}")%>' /></td>
                                    </tr>

                                </table>
                            </div>
                    </div>
                    <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Sačuvaj" ValidationGroup="Insert" />
                    &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Otkaži" />

                    </div>
                    <script type="text/javascript">
                        $(function () {
                            $(".datefield").datepicker({
                                numberOfMonths: 3, showCurrentAtPos: 2, showButtonPanel: true, dateFormat: "dd.mm.yy."});
                        });
                    </script>
                </EditItemTemplate>
                <ItemTemplate>
                    <div style="display: block;">
                    <div style="width: 100%; display: inline-block; vertical-align: top;">
                        <table style="width: 100%;">
                            <tr style="width: 100%;">
                                <td><asp:Label ID="ImeLabel" runat="server" Font-Size="Larger" Font-Bold="true" Text='<%# Bind("Ime") %>' /></td>
                            </tr>
                        </table>
                    </div>
                    </div>

                    <div style="display: block;">
                            <div style="width: 33%; display: inline-block; vertical-align: top;">
                                <table>
                                    <tr>
                                        <td colspan="2">Broj partije:</td>
                                        <td colspan="2">
                                            <asp:Label ID="BrojPartijeLabel" runat="server" Text='<%# Bind("BrojPartije") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Ibr:</td>
                                        <td colspan="2">
                                            <asp:Label ID="ResenjeBrojLabel" runat="server" Text='<%# Bind("ResenjeBroj") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Iv b.</td>
                                        <td colspan="2">
                                            <asp:Label ID="IVbLabel" runat="server" Text='<%# Bind("IVb") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Pb.</td>
                                        <td colspan="2">
                                            <asp:Label ID="PbLabel" runat="server" Text='<%# Bind("Pb") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Mal.br:</td>
                                        <td colspan="2">
                                            <asp:Label ID="MalBrojLabel" runat="server" Text='<%# Bind("MalBroj") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Izvršni organ:</td>
                                        <td colspan="2">
                                            <asp:Label ID="SudLabel" runat="server" Text='<%# Bind("SudNaziv") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Organ nadležan za<br />
                                            parnični postupak:</td>
                                        <td colspan="2">
                                            <asp:Label ID="Sud1Label" runat="server" Text='<%# Bind("Sud1Naziv") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Dug od</td>
                                        <td colspan="2">
                                            <asp:Label ID="DugOdLabel" runat="server" Text='<%# Bind("DugOd", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Dug do</td>
                                        <td colspan="2">
                                            <asp:Label ID="DugDoLabel" runat="server" Text='<%# Bind("DugDo", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Predato dana:</td>
                                        <td colspan="2"><asp:Label ID="PredatoDanaLabel" runat="server" Text='<%# Bind("PredatoDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Donijeto dana:</td>
                                        <td colspan="2"><asp:Label ID="DonetoDanaLabel" runat="server" Text='<%# Bind("DonetoDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Osn. dug:</td><td> <asp:Label ID="OsnovniDugLabel" runat="server" Text='<%# Bind("OsnovniDug") %>' /></td>
                                        <td>Po prig.:</td><td><asp:Label ID="IznosPoPrigovoruLabel" runat="server" Text='<%# Bind("IznosPoPrigovoru") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Adv.tar.:</td><td><asp:Label ID="AdvTarifaLabel" runat="server" Text='<%# Bind("AdvTarifa") %>' /></td>
                                        <td>Po prig.:</td><td><asp:Label ID="ATPoPrigovoruLabel" runat="server" Text='<%# Bind("ATPoPrigovoru")%>' /></td>
                                            
                                    </tr>
                                    <tr>
                                        <td>T. izvr.:</td><td><asp:Label ID="SudskeTakseLabel" runat="server" Text='<%# Bind("SudskeTakse") %>' /></td>
                                        <td>Po prig.:</td><td><asp:Label ID="TaksaPoPrigovoruLabel" runat="server" Text='<%# Bind("TaksaPoPrigovoru")%>' />
                                            </td>
                                    </tr>
                                    <tr>
                                        <td  colspan="2">Dodatni AT:</td>
                                        <td colspan="2"><asp:Label  ID="DodatniATLabel" runat="server" Text='<%# Bind("DodatniAT") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Ukupno dug:</td>
                                        <td colspan="2">
                                            <asp:Label ID="DugTotalLabel" runat="server" Text='<%# Bind("DugTotal", "{0:f2}") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">Promjena sredstva izvršenja predložena na:</td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Pokretnoj imovini</td>
                                        <td colspan="2"><asp:CheckBox ID="PredlPokrImovinaCheckBox" runat="server" Checked='<%# Bind("PredlPokrImovina") %>' Enabled="false" /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Predato dana:</td>
                                        <td colspan="2"><asp:Label ID="PredlPokrImPredDana" CssClass="datefield" runat="server" Text='<%# Bind("PredlPokrImPredDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Donijeto dana:</td>
                                        <td colspan="2"><asp:Label ID="PredlPokrImDonDana" CssClass="datefield" runat="server" Text='<%# Bind("PredlPokrImDonDana", "{0:d}")%>' /></td>
                                    </tr>

                                    <tr>
                                        <td colspan="2">Nepokretnoj imovini</td>
                                        <td colspan="2"><asp:CheckBox ID="PredlNepokImovinaCheckBox" runat="server" Checked='<%# Bind("PredlNepokImovina") %>' enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Predato dana:</td>
                                        <td colspan="2"><asp:Label ID="PredlNepImPredDana" CssClass="datefield" runat="server" Text='<%# Bind("PredlNepImPredDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">Donijeto dana:</td>
                                        <td colspan="2"><asp:Label ID="PredlNepImDonDana" CssClass="datefield" runat="server" Text='<%# Bind("PredlNepImDonDana", "{0:d}")%>' /></td>
                                    </tr>
                                </table>
                            </div>
                            <div style="width: 33%; display: inline-block; vertical-align: top;">
                                <table>
                                    <tr>
                                        <td>Napomena:</td>
                                        <td><asp:Label ID="NapomenaLabel" runat="server" Text='<%# Bind("Napomena") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Odlaganje:</td>
                                        <td><asp:CheckBox ID="OdlaganjeCheckBox" runat="server" Checked='<%# Bind("Odlaganje") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Odlaganje do:</td>
                                        <td><asp:Label ID="OdlaganjeDoLabel" runat="server" Text='<%# Bind("OdlaganjeDo", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Predlog odbačen:</td>
                                        <td><asp:CheckBox ID="OdbacenCheckBox" runat="server" Checked='<%# Bind("Odbacen") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Predlog odbijen:</td>
                                        <td><asp:CheckBox ID="OdbijenCheckBox" runat="server" Checked='<%# Bind("Odbijen") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Prekinut:</td>
                                        <td><asp:CheckBox ID="PrekinutCheckBox" runat="server" Checked='<%# Bind("Prekinut") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Obustavljen</td>
                                        <td><asp:CheckBox ID="ObustavljenCheckBox" runat="server" Checked='<%# Bind("Obustavljen") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Prigovor:</td>
                                        <td><asp:CheckBox ID="PrigovorCheckBox" runat="server" Checked='<%# Bind("Prigovor") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Prigovor usvojen:</td>
                                        <td><asp:CheckBox ID="PrigovorUsvojenCheckBox" runat="server" Checked='<%# Bind("PrigovorUsvojen")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Prigovor odbijen:</td>
                                        <td><asp:CheckBox ID="PrigovorOdbijenCheckBox" runat="server" Checked='<%# Bind("PrigovorOdbijen")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Prigovor odbačen:</td>
                                        <td><asp:CheckBox ID="PrigovorOdbacenCheckBox" runat="server" Checked='<%# Bind("PrigovorOdbacen")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Fakturisano povjeriocu:</td>
                                        <td><asp:CheckBox ID="FakturisanoCheckBox" runat="server" Checked='<%# Bind("Fakturisano") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Fakturisano povjeriocu %:</td>
                                        <td><asp:Label ID="FakturisanoProcenatLabel" runat="server" Text='<%# Bind("FakturisanoProcenat") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Popis:</td>
                                        <td><asp:CheckBox ID="PopisCheckBox" runat="server" Checked='<%# Bind("Popis") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Procjena:</td>
                                        <td><asp:CheckBox ID="ProcenaCheckBox" runat="server" Checked='<%# Bind("Procena") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Prodaja:</td>
                                        <td><asp:CheckBox ID="ProdajaCheckBox" runat="server" Checked='<%# Bind("Prodaja") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Nema pokretne imovine:</td>
                                        <td><asp:CheckBox ID="NemaPokretneImovineCheckBox" runat="server" Checked='<%# Bind("NemaPokretneImovine")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Zaključena:</td>
                                        <td><asp:CheckBox ID="ZakljucenaCheckBox" runat="server" Checked='<%# Bind("Zakljucena") %>' Enabled="false"/></td>
                                    </tr>
                                </table>
                            </div>
                            <div style="width: 33%; display: inline-block; vertical-align: top;">
                                <table>
                                    <tr>
                                        <td>Mrtav:</td>
                                        <td><asp:CheckBox ID="MrtavCheckBox" runat="server" Checked='<%# Bind("Mrtav")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Poravnanje:</td>
                                        <td><asp:CheckBox ID="PoravnanjeCheckBox" runat="server" Checked='<%# Bind("Poravnanje")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Izvršno rešenje suda:</td>
                                        <td><asp:CheckBox ID="IzvrsnoResenjeSudaCheckBox" runat="server" Checked='<%# Bind("IzvrsnoResenjeSuda")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Izvršno dana:</td>
                                        <td><asp:Label ID="IzvrsnoResenjeDatum" CssClass="datefield" runat="server" Text='<%# Bind("IzvrsnoResenjeDatum", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Prvostepena presuda:</td>
                                        <td><asp:CheckBox ID="PrvostepenaPresudaCheckBox" runat="server" Checked='<%# Bind("PrvostepenaPresuda")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Donijeta dana:</td>
                                        <td><asp:Label ID="PrvostepenaPresudaDatum" CssClass="datefield" runat="server" Text='<%# Bind("PrvostepenaPresudaDatum", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Žalba:</td>
                                        <td><asp:CheckBox ID="ZalbaCheckBox" runat="server" Checked='<%# Bind("Zalba")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Drugostepena presuda:</td>
                                        <td><asp:CheckBox ID="DrugostepenaPresudaCheckBox" runat="server" Checked='<%# Bind("DrugostepenaPresuda")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Donijeta dana:</td>
                                        <td><asp:Label ID="DrugostepenaPresudaDatum" CssClass="datefield" runat="server" Text='<%# Bind("DrugostepenaPresudaDatum", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Izvršno dana:</td>
                                        <td><asp:Label ID="IzvrsnoDanaLabel" runat="server" Text='<%# Bind("IzvrsnoDana", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Zaključak/nalog:</td>
                                        <td><asp:CheckBox ID="ZakljucakNalogCheckBox" runat="server" Checked='<%# Bind("ZakljucakNalog")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Nisu postupili po zaključku/nalogu:</td>
                                        <td><asp:CheckBox ID="ZakljucakNalogNisuPostupiliCheckBox" runat="server" Checked='<%# Bind("ZakljucakNalogNisuPostupili")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Izvršenje po presudi/rješenju:</td>
                                        <td><asp:CheckBox ID="IzvrsenjePoPresudiCheckBox" runat="server" Checked='<%# Bind("IzvrsenjePoPresudi")%>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Uplatio:</td>
                                        <td><asp:Label ID="UplatioLabel" runat="server" Text='<%# Bind("Uplatio")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Fakturisati:</td>
                                        <td><asp:CheckBox ID="FakturisatiCheckBox" runat="server" Checked='<%# Bind("Fakturisati") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Ne fakturisati:</td>
                                        <td><asp:CheckBox ID="NeFakturisatiCheckBox" runat="server" Checked='<%# Bind("NeFakturisati") %>' Enabled="false"/></td>
                                    </tr>
                                    <tr>
                                        <td>Dodatno fakturisati:</td>
                                        <td><asp:CheckBox ID="DodatnoFakturisatiCheckBox" runat="server" Checked='<%# Bind("DodatnoFakturisati") %>' Enabled="false" /></td>
                                    </tr>

                                    <tr>
                                        <td>Broj profakture:</td>
                                        <td><asp:Label ID="BrojProfaktureLabel" runat="server" Text='<%# Bind("BrojProfakture") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Datum profakture:</td>
                                        <td><asp:Label ID="DatumProfaktureLabel" runat="server" Text='<%# Bind("DatumProfakture", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Broj fakture:</td>
                                        <td><asp:Label ID="BrojFaktureLabel" runat="server" Text='<%# Bind("BrojFakture") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Datum fakture:</td>
                                        <td><asp:Label ID="DatumFaktureLabel" runat="server" Text='<%# Bind("DatumFakture", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Broj dodatne profakture:</td>
                                        <td><asp:Label ID="Label7" runat="server" Text='<%# Bind("BrojDodatneProfakture") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Datum dodatne profakture:</td>
                                        <td><asp:Label ID="Label8" runat="server" Text='<%# Bind("DatumDodatneProfakture", "{0:d}")%>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Broj dodatne fakture:</td>
                                        <td><asp:Label ID="Label9" runat="server" Text='<%# Bind("BrojDodatneFakture") %>' /></td>
                                    </tr>
                                    <tr>
                                        <td>Datum dodatne fakture:</td>
                                        <td><asp:Label ID="Label10" runat="server" Text='<%# Bind("DatumDodatneFakture", "{0:d}")%>' /></td>
                                    </tr>

                                    <tr>
                                        <td>Nekretnina:</td>
                                        <td><asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Bind("ImaNekretninu")%>' Enabled="false" /></td>
                                    </tr>
                                    <tr>
                                        <td>Vozilo:</td>
                                        <td><asp:CheckBox ID="CheckBox2" runat="server" Checked='<%# Bind("ImaVozilo")%>' Enabled="false" /></td>
                                    </tr>
                                    <tr>
                                        <td>Zaposlen:</td>
                                        <td><asp:CheckBox ID="CheckBox3" runat="server" Checked='<%# Bind("Zaposlen")%>' Enabled="false" /></td>
                                    </tr>
                                    <tr>
                                        <td>Penzioner:</td>
                                        <td><asp:CheckBox ID="CheckBox4" runat="server" Checked='<%# Bind("Penzioner")%>' Enabled="false" /></td>
                                    </tr>
                                </table>
                            </div>
                    </div>
                    
                    <div style="display: block;"><asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" CommandName="Edit" Text="Izmijeni" />
                    &nbsp;
                    </div>

                </ItemTemplate>
            </asp:FormView>
            <asp:FormView ID="FormView2" runat="server" DataKeyNames="PartijaID" DataSourceID="SqlDataSource21" Width="100%">
                <EditItemTemplate>
                    Izmjene nisu moguće.
                </EditItemTemplate>
                <ItemTemplate>
                    <div style="display: block;">
                        <div style="width: 100%; display: inline-block; vertical-align: top;">
                            <table style="width: 100%;">
                                <tr style="width: 100%;">
                                    <td>
                                        <asp:Label ID="ImeLabel0" runat="server" Font-Bold="true" Font-Size="Larger" Text='<%# Bind("Ime") %>' />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div style="display: block;">
                        <div style="width: 33%; display: inline-block; vertical-align: top;">
                            <table>
                                <tr>
                                    <td>Broj partije:</td>
                                    <td>
                                        <asp:Label ID="BrojPartijeLabel0" runat="server" Text='<%# Bind("BrojPartije") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Ibr:</td>
                                    <td>
                                        <asp:Label ID="ResenjeBrojLabel0" runat="server" Text='<%# Bind("ResenjeBroj") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Iv b.</td>
                                    <td>
                                        <asp:Label ID="IVbLabel0" runat="server" Text='<%# Bind("IVb") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Pb.</td>
                                    <td>
                                        <asp:Label ID="PbLabel0" runat="server" Text='<%# Bind("Pb") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Mal.br:</td>
                                    <td>
                                        <asp:Label ID="MalBrojLabel0" runat="server" Text='<%# Bind("MalBroj") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Izvršni organ:</td>
                                    <td>
                                        <asp:Label ID="SudLabel0" runat="server" Text='<%# Bind("SudNaziv") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Organ nadležan za<br /> parnični postupak:</td>
                                    <td>
                                        <asp:Label ID="Sud1Label0" runat="server" Text='<%# Bind("Sud1Naziv") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Dug od</td>
                                    <td>
                                        <asp:Label ID="DugOdLabel0" runat="server" Text='<%# Bind("DugOd", "{0:d}")%>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Dug do</td>
                                    <td>
                                        <asp:Label ID="DugDoLabel0" runat="server" Text='<%# Bind("DugDo", "{0:d}")%>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Osnovni dug:</td>
                                    <td>
                                        <asp:Label ID="OsnovniDugLabel0" runat="server" Text='<%# Bind("OsnovniDug") %>' />
                                    </td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Po prigovoru:</td>
                                    <td>
                                        <asp:Label ID="IznosPoPrigovoruLabel0" runat="server" Text='<%# Bind("IznosPoPrigovoru") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Adv. tarifa:</td>
                                    <td>
                                        <asp:Label ID="AdvTarifaLabel0" runat="server" Text='<%# Bind("AdvTarifa") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Taksa za izvr.:</td>
                                    <td>
                                        <asp:Label ID="SudskeTakseLabel0" runat="server" Text='<%# Bind("SudskeTakse") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Ukupno dug:</td>
                                    <td>
                                        <asp:Label ID="DugTotalLabel0" runat="server" Text='<%# Bind("DugTotal", "{0:f2}") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Predato dana:</td>
                                    <td>
                                        <asp:Label ID="PredatoDanaLabel0" runat="server" Text='<%# Bind("PredatoDana", "{0:d}")%>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Donijeto dana:</td>
                                    <td>
                                        <asp:Label ID="DonetoDanaLabel0" runat="server" Text='<%# Bind("DonetoDana", "{0:d}")%>' />
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div style="width: 33%; display: inline-block; vertical-align: top;">
                            <table>
                                <tr>
                                    <td>Napomena:</td>
                                    <td>
                                        <asp:Label ID="NapomenaLabel0" runat="server" Text='<%# Bind("Napomena") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Odlaganje:</td>
                                    <td>
                                        <asp:CheckBox ID="OdlaganjeCheckBox1" runat="server" Checked='<%# Bind("Odlaganje") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Odlaganje do:</td>
                                    <td>
                                        <asp:Label ID="OdlaganjeDoLabel0" runat="server" Text='<%# Bind("OdlaganjeDo", "{0:d}")%>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Predlog odbačen:</td>
                                    <td>
                                        <asp:CheckBox ID="OdbacenCheckBox1" runat="server" Checked='<%# Bind("Odbacen") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Prekinut:</td>
                                    <td>
                                        <asp:CheckBox ID="PrekinutCheckBox1" runat="server" Checked='<%# Bind("Prekinut") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Predlog odbijen:</td>
                                    <td>
                                        <asp:CheckBox ID="OdbijenCheckBox1" runat="server" Checked='<%# Bind("Odbijen") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Obustavljen</td>
                                    <td>
                                        <asp:CheckBox ID="ObustavljenCheckBox1" runat="server" Checked='<%# Bind("Obustavljen") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fakturisano povjeriocu</td>
                                    <td>
                                        <asp:CheckBox ID="FakturisanoCheckBox1" runat="server" Checked='<%# Bind("Fakturisano") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fakturisano povjeriocu %</td>
                                    <td>
                                        <asp:Label ID="FakturisanoProcenatLabel0" runat="server" Text='<%# Bind("FakturisanoProcenat") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Prigovor</td>
                                    <td>
                                        <asp:CheckBox ID="PrigovorCheckBox1" runat="server" Checked='<%# Bind("Prigovor") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Popis:</td>
                                    <td>
                                        <asp:CheckBox ID="PopisCheckBox1" runat="server" Checked='<%# Bind("Popis") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Procjena:</td>
                                    <td>
                                        <asp:CheckBox ID="ProcenaCheckBox1" runat="server" Checked='<%# Bind("Procena") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Prodaja:</td>
                                    <td>
                                        <asp:CheckBox ID="ProdajaCheckBox1" runat="server" Checked='<%# Bind("Prodaja") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Zaključena:</td>
                                    <td>
                                        <asp:CheckBox ID="ZakljucenaCheckBox1" runat="server" Checked='<%# Bind("Zakljucena") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fakturisati:</td>
                                    <td>
                                        <asp:CheckBox ID="FakturisatiCheckBox1" runat="server" Checked='<%# Bind("Fakturisati") %>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Ne fakturisati:</td>
                                    <td>
                                        <asp:CheckBox ID="NeFakturisatiCheckBox1" runat="server" Checked='<%# Bind("NeFakturisati") %>' Enabled="false" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div style="width: 33%; display: inline-block; vertical-align: top;">
                            <table>
                                <tr>
                                    <td>Broj profakture:</td>
                                    <td>
                                        <asp:Label ID="BrojProfaktureLabel0" runat="server" Text='<%# Bind("BrojProfakture") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Datum profakture:</td>
                                    <td>
                                        <asp:Label ID="DatumProfaktureLabel0" runat="server" Text='<%# Bind("DatumProfakture", "{0:d}")%>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Broj fakture:</td>
                                    <td>
                                        <asp:Label ID="BrojFaktureLabel0" runat="server" Text='<%# Bind("BrojFakture") %>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Datum fakture:</td>
                                    <td>
                                        <asp:Label ID="DatumFaktureLabel0" runat="server" Text='<%# Bind("DatumFakture", "{0:d}")%>' />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Prigovor usvojen:</td>
                                    <td>
                                        <asp:CheckBox ID="PrigovorUsvojenCheckBox1" runat="server" Checked='<%# Bind("PrigovorUsvojen")%>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Prigovor odbijen:</td>
                                    <td>
                                        <asp:CheckBox ID="PrigovorOdbijenCheckBox1" runat="server" Checked='<%# Bind("PrigovorOdbijen")%>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Prigovor odbačen:</td>
                                    <td>
                                        <asp:CheckBox ID="PrigovorOdbacenCheckBox0" runat="server" Checked='<%# Bind("PrigovorOdbacen")%>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Taksa po prigovoru:</td>
                                    <td>
                                        <asp:Label ID="TaksaPoPrigovoruLabel0" runat="server" Text='<%# Bind("TaksaPoPrigovoru")%>' />
                                    </td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>AT po prigovoru:</td>
                                    <td>
                                        <asp:Label ID="ATPoPrigovoruLabel0" runat="server" Text='<%# Bind("ATPoPrigovoru")%>' />
                                    </td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Poravnanje:</td>
                                    <td>
                                        <asp:CheckBox ID="PoravnanjeCheckBox1" runat="server" Checked='<%# Bind("Poravnanje")%>' Enabled="false" />
                                    </td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Izvršno dana:</td>
                                    <td>
                                        <asp:Label ID="IzvrsnoDanaLabel0" runat="server" Text='<%# Bind("IzvrsnoDana", "{0:d}")%>' />
                                    </td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Uplatio:</td>
                                    <td>
                                        <asp:CheckBox ID="UplatioCheckBox1" runat="server" Checked='<%# Eval("Uplatio").Equals("1")%>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Nema pokretne imovine:</td>
                                    <td>
                                        <asp:CheckBox ID="NemaPokretneImovineCheckBox1" runat="server" Checked='<%# Bind("NemaPokretneImovine")%>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Zaključak/nalog:</td>
                                    <td>
                                        <asp:CheckBox ID="ZakljucakNalogCheckBox1" runat="server" Checked='<%# Bind("ZakljucakNalog")%>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Nisu postupili po zaključku/nalogu:</td>
                                    <td>
                                        <asp:CheckBox ID="ZakljucakNalogNisuPostupiliCheckBox1" runat="server" Checked='<%# Bind("ZakljucakNalogNisuPostupili")%>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Mrtav:</td>
                                    <td>
                                        <asp:CheckBox ID="MrtavCheckBox1" runat="server" Checked='<%# Bind("Mrtav")%>' Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Izvršenje po presudi/rješenju:</td>
                                    <td>
                                        <asp:CheckBox ID="IzvrsenjePoPresudiCheckBox1" runat="server" Checked='<%# Bind("IzvrsenjePoPresudi")%>' Enabled="false" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:FormView>
            <br />
        </asp:View>
        <asp:View ID="vKartica1" runat="server">
            Kartica dužnik - povjerioc:<br />
            <asp:SqlDataSource ID="SqlDataSource4" runat="server" 
                ConflictDetection="CompareAllValues" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM [Kartica] WHERE [PromjenaID] = @original_PromjenaID" 
                InsertCommand="INSERT INTO [Kartica] ([VrstaPromjeneID], [PartijaID], [DuznikID], [Datum], [KontoBroj], [NazivKonta], [OpisPromjene], [Dug], [Pot], [KlijentID]) VALUES (1, @PartijaID,dbo.dajDuznikaPartije(@PartijaID), @Datum, coalesce(@KontoBroj, dbo.dajPodrazumijevaniKonto(1)), @NazivKonta, @OpisPromjene, @Dug, @Pot, @KlijentID)" 
                OldValuesParameterFormatString="original_{0}" 
                SelectCommand="SELECT * FROM [Kartica] WHERE (([PartijaID] = @PartijaID) AND ([VrstaPromjeneID] = @VrstaPromjeneID)) ORDER BY Datum, PromjenaID" 
                
                
                
                UpdateCommand="UPDATE [Kartica] SET [Datum] = @Datum, [KontoBroj] = @KontoBroj, [NazivKonta] = @NazivKonta, [OpisPromjene] = @OpisPromjene, [Dug] = @Dug, [Pot] = @Pot WHERE [PromjenaID] = @original_PromjenaID ">
                <DeleteParameters>
                    <asp:Parameter Name="original_PromjenaID" Type="Int64" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:QueryStringParameter Name="PartijaID" QueryStringField="ID" Type="Int64" />
                    <asp:Parameter DbType="DateTime" Name="Datum" />
                    <asp:Parameter Name="KontoBroj" Type="String" />
                    <asp:Parameter Name="NazivKonta" Type="String" />
                    <asp:Parameter Name="OpisPromjene" Type="String" />
                    <asp:Parameter Name="Dug" Type="Decimal" />
                    <asp:Parameter Name="Pot" Type="Decimal" />
                    <asp:SessionParameter DefaultValue="0" Name="KlijentID" 
                        SessionField="KlijentID" />
                </InsertParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="PartijaID" 
                        QueryStringField="ID" Type="Int64" />
                    <asp:Parameter DefaultValue="1" Name="VrstaPromjeneID" Type="Int32" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter DbType="DateTime" Name="Datum" />
                    <asp:Parameter Name="KontoBroj" Type="String" />
                    <asp:Parameter Name="NazivKonta" Type="String" />
                    <asp:Parameter Name="OpisPromjene" Type="String" />
                    <asp:Parameter Name="Dug" Type="Decimal" />
                    <asp:Parameter Name="Pot" Type="Decimal" />
                    <asp:Parameter Name="original_PromjenaID" Type="Int64" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource10" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT SUM(Dug) AS UkupnoDug, SUM(Pot) AS UkupnoPot, SUM(Dug-Pot) AS UkupnoSuma
FROM Kartica WHERE PartijaID = @ID AND VrstaPromjeneID = 1">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView7" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="PromjenaID" 
                DataSourceID="SqlDataSource4" Width="706px">
                <Columns>
                    <asp:BoundField DataField="PromjenaID" HeaderText="Rbr." InsertVisible="False" 
                        ReadOnly="True" SortExpression="PromjenaID"><ItemStyle Width="80px" /></asp:BoundField>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:d} " 
                        HeaderText="Datum" SortExpression="Datum" ApplyFormatInEditMode="True"><ItemStyle Width="120px" /></asp:BoundField>
                    <asp:BoundField DataField="KontoBroj" HeaderText="Konto" 
                        SortExpression="KontoBroj"><ItemStyle Width="80px" /></asp:BoundField>
                    <asp:BoundField DataField="OpisPromjene" HeaderText="Opis promjene" 
                        SortExpression="OpisPromjene"><ItemStyle Width="120px" /></asp:BoundField>
                    <asp:TemplateField HeaderText="Dug" SortExpression="Dug"><EditItemTemplate><asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Dug") %>'></asp:TextBox></EditItemTemplate><ItemTemplate><asp:Label ID="Label1" runat="server" Text='<%# Bind("Dug") %>'></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Right" Width="100px" /></asp:TemplateField>
                    <asp:TemplateField HeaderText="Pot" SortExpression="Pot"><EditItemTemplate><asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Pot") %>'></asp:TextBox></EditItemTemplate><ItemTemplate><asp:Label ID="Label2" runat="server" Text='<%# Bind("Pot") %>'></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Right" Width="100px" /></asp:TemplateField>
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                        ShowEditButton="True" UpdateText="Potvrdi"><ItemStyle Width="100px" /></asp:CommandField>
                </Columns>
            </asp:GridView>
            <asp:GridView ID="GridView8" runat="server" AutoGenerateColumns="False" 
                BorderStyle="None" BorderWidth="0px" DataSourceID="SqlDataSource10" 
                GridLines="None">
                <Columns>
                    <asp:TemplateField><ItemStyle Width="395px" /></asp:TemplateField>
                    <asp:BoundField DataField="UkupnoDug" HeaderText="Suma dug" ReadOnly="True" 
                        SortExpression="UkupnoDug"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="UkupnoPot" HeaderText="Suma pot" ReadOnly="True" 
                        SortExpression="UkupnoPot"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="UkupnoSuma" HeaderText="Saldo" ReadOnly="True" 
                        SortExpression="UkupnoSuma"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                </Columns>
            </asp:GridView>
            <br />
            <asp:Button ID="Button1" runat="server" Text="Dodaj novu promjenu" OnClick="Button1_Click" />
            <br />
        </asp:View>
        <asp:View ID="vKartica2" runat="server">
            Kartica dužnik - advokat:<br />
            <asp:SqlDataSource ID="SqlDataSource5" runat="server" 
                ConflictDetection="CompareAllValues" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM [Kartica] WHERE [PromjenaID] = @original_PromjenaID" 
                InsertCommand="INSERT INTO [Kartica] ([VrstaPromjeneID], [PartijaID],DuznikIDm [Datum], [KontoBroj], [NazivKonta], [OpisPromjene], [Dug], [Pot]) VALUES (2, @PartijaID, dbo.dajDuznikaPartije(@PartijaID), @Datum, coalesce(@KontoBroj, dbo.dajPodrazumijevaniKonto(2)), @NazivKonta, @OpisPromjene, @Dug, @Pot)" 
                OldValuesParameterFormatString="original_{0}" 
                SelectCommand="SELECT * FROM [Kartica] WHERE (([PartijaID] = @PartijaID) AND ([VrstaPromjeneID] = 2)) ORDER BY Datum, PromjenaID" 
                
                
                
                UpdateCommand="UPDATE [Kartica] SET[Datum] = @Datum, [KontoBroj] = @KontoBroj, [NazivKonta] = @NazivKonta, [OpisPromjene] = @OpisPromjene, [Dug] = @Dug, [Pot] = @Pot WHERE [PromjenaID] = @original_PromjenaID">
                <DeleteParameters>
                    <asp:Parameter Name="original_PromjenaID" Type="Int64" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:QueryStringParameter Name="PartijaID" QueryStringField="ID" Type="Int64" />
                    <asp:Parameter DbType="DateTime" Name="Datum" />
                    <asp:Parameter Name="KontoBroj" Type="String" />
                    <asp:Parameter Name="NazivKonta" Type="String" />
                    <asp:Parameter Name="OpisPromjene" Type="String" />
                    <asp:Parameter Name="Dug" Type="Decimal" />
                    <asp:Parameter Name="Pot" Type="Decimal" />
                </InsertParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="PartijaID" 
                        QueryStringField="ID" Type="Int64" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter DbType="DateTime" Name="Datum" />
                    <asp:Parameter Name="KontoBroj" Type="String" />
                    <asp:Parameter Name="NazivKonta" Type="String" />
                    <asp:Parameter Name="OpisPromjene" Type="String" />
                    <asp:Parameter Name="Dug" Type="Decimal" />
                    <asp:Parameter Name="Pot" Type="Decimal" />
                    <asp:Parameter Name="original_PromjenaID" Type="Int64" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource11" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT SUM(Dug) AS UkupnoDug, SUM(Pot) AS UkupnoPot, SUM(Dug-Pot) AS UkupnoSuma
FROM Kartica WHERE PartijaID = @ID AND VrstaPromjeneID = 2">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView9" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="PromjenaID" 
                DataSourceID="SqlDataSource5" Width="706px">
                <Columns>
                    <asp:BoundField DataField="PromjenaID" HeaderText="Rbr." InsertVisible="False" 
                        ReadOnly="True" SortExpression="PromjenaID"><ItemStyle Width="80px" /></asp:BoundField>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:d} " 
                        HeaderText="Datum" SortExpression="Datum" ApplyFormatInEditMode="True"><ItemStyle Width="120px" /></asp:BoundField>
                    <asp:BoundField DataField="KontoBroj" HeaderText="Konto" 
                        SortExpression="KontoBroj"><ItemStyle Width="80px" /></asp:BoundField>
                    <asp:BoundField DataField="OpisPromjene" HeaderText="Opis promjene" 
                        SortExpression="OpisPromjene"><ItemStyle Width="120px" /></asp:BoundField>
                    <asp:TemplateField HeaderText="Dug" SortExpression="Dug"><EditItemTemplate><asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Dug") %>'></asp:TextBox></EditItemTemplate><ItemTemplate><asp:Label ID="Label3" runat="server" Text='<%# Bind("Dug") %>'></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Right" Width="100px" /></asp:TemplateField>
                    <asp:TemplateField HeaderText="Pot" SortExpression="Pot"><EditItemTemplate><asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Pot") %>'></asp:TextBox></EditItemTemplate><ItemTemplate><asp:Label ID="Label4" runat="server" Text='<%# Bind("Pot") %>'></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Right" Width="100px" /></asp:TemplateField>
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                        ShowEditButton="True" UpdateText="Potvrdi"><ItemStyle Width="100px" /></asp:CommandField>
                </Columns>
            </asp:GridView>
            <asp:GridView ID="GridView10" runat="server" AutoGenerateColumns="False" 
                BorderStyle="None" BorderWidth="0px" DataSourceID="SqlDataSource11" 
                GridLines="None">
                <Columns>
                    <asp:TemplateField><ItemStyle Width="395px" /></asp:TemplateField>
                    <asp:BoundField DataField="UkupnoDug" HeaderText="Suma dug" ReadOnly="True" 
                        SortExpression="UkupnoDug"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="UkupnoPot" HeaderText="Suma pot" ReadOnly="True" 
                        SortExpression="UkupnoPot"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="UkupnoSuma" HeaderText="Saldo" ReadOnly="True" 
                        SortExpression="UkupnoSuma"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                </Columns>
            </asp:GridView>
            <asp:Button ID="Button2" runat="server" Text="Dodaj novu promjenu" OnClick="Button2_Click" />
            <br />
        </asp:View>
        <asp:View ID="vKartica3" runat="server">
            Kartica povjerioc - advokat:<br />
            <asp:SqlDataSource ID="SqlDataSource6" runat="server" 
                ConflictDetection="CompareAllValues" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM [Kartica] WHERE [PromjenaID] = @original_PromjenaID" 
                InsertCommand="INSERT INTO [Kartica] ([VrstaPromjeneID], [PartijaID], DuznikID, [Datum], [KontoBroj], [NazivKonta], [OpisPromjene], [Dug], [Pot]) VALUES (3, @PartijaID, dbo.dajDuznikaPartije(@PartijaID), @Datum, coalesce(@KontoBroj, dbo.dajPodrazumijevaniKonto(3)), @NazivKonta, @OpisPromjene, @Dug, @Pot)" 
                OldValuesParameterFormatString="original_{0}" 
                SelectCommand="SELECT * FROM [Kartica] WHERE (([PartijaID] = @PartijaID) AND ([VrstaPromjeneID] = 3)) ORDER BY Datum, PromjenaID" 
                
                
                
                UpdateCommand="UPDATE [Kartica] SET   [Datum] = @Datum, [KontoBroj] = @KontoBroj, [NazivKonta] = @NazivKonta, [OpisPromjene] = @OpisPromjene, [Dug] = @Dug, [Pot] = @Pot WHERE [PromjenaID] = @original_PromjenaID ">
                <DeleteParameters>
                    <asp:Parameter Name="original_PromjenaID" Type="Int64" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:QueryStringParameter Name="PartijaID" QueryStringField="ID" Type="Int64" />
                    <asp:Parameter DbType="DateTime" Name="Datum" />
                    <asp:Parameter Name="KontoBroj" Type="String" />
                    <asp:Parameter Name="NazivKonta" Type="String" />
                    <asp:Parameter Name="OpisPromjene" Type="String" />
                    <asp:Parameter Name="Dug" Type="Decimal" />
                    <asp:Parameter Name="Pot" Type="Decimal" />
                </InsertParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="PartijaID" 
                        QueryStringField="ID" Type="Int64" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter DbType="DateTime" Name="Datum" />
                    <asp:Parameter Name="KontoBroj" Type="String" />
                    <asp:Parameter Name="NazivKonta" Type="String" />
                    <asp:Parameter Name="OpisPromjene" Type="String" />
                    <asp:Parameter Name="Dug" Type="Decimal" />
                    <asp:Parameter Name="Pot" Type="Decimal" />
                    <asp:Parameter Name="original_PromjenaID" Type="Int64" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource12" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT SUM(Dug) AS UkupnoDug, SUM(Pot) AS UkupnoPot, SUM(Dug-Pot) AS UkupnoSuma
FROM Kartica WHERE PartijaID = @ID AND VrstaPromjeneID = 3">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView11" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="PromjenaID" 
                DataSourceID="SqlDataSource6" Width="706px">
                <Columns>
                    <asp:BoundField DataField="PromjenaID" HeaderText="Rbr." InsertVisible="False" 
                        ReadOnly="True" SortExpression="PromjenaID"><ItemStyle Width="80px" /></asp:BoundField>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:d} " 
                        HeaderText="Datum" SortExpression="Datum" ApplyFormatInEditMode="True"><ItemStyle Width="120px" /></asp:BoundField>
                    <asp:BoundField DataField="KontoBroj" HeaderText="Konto" 
                        SortExpression="KontoBroj"><ItemStyle Width="80px" /></asp:BoundField>
                    <asp:BoundField DataField="OpisPromjene" HeaderText="Opis promjene" 
                        SortExpression="OpisPromjene"><ItemStyle Width="120px" /></asp:BoundField>
                    <asp:TemplateField HeaderText="Dug" SortExpression="Dug"><EditItemTemplate><asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Dug") %>'></asp:TextBox></EditItemTemplate><ItemTemplate><asp:Label ID="Label5" runat="server" Text='<%# Bind("Dug") %>'></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Right" Width="100px" /></asp:TemplateField>
                    <asp:TemplateField HeaderText="Pot" SortExpression="Pot"><EditItemTemplate><asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Pot") %>'></asp:TextBox></EditItemTemplate><ItemTemplate><asp:Label ID="Label6" runat="server" Text='<%# Bind("Pot") %>'></asp:Label></ItemTemplate><ItemStyle HorizontalAlign="Right" Width="100px" /></asp:TemplateField>
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                        ShowEditButton="True" UpdateText="Potvrdi"><ItemStyle Width="100px" /></asp:CommandField>
                </Columns>
            </asp:GridView>
            <asp:GridView ID="GridView12" runat="server" AutoGenerateColumns="False" 
                BorderStyle="None" BorderWidth="0px" DataSourceID="SqlDataSource12" 
                GridLines="None">
                <Columns>
                    <asp:TemplateField><ItemStyle Width="395px" /></asp:TemplateField>
                    <asp:BoundField DataField="UkupnoDug" HeaderText="Suma dug" ReadOnly="True" 
                        SortExpression="UkupnoDug"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="UkupnoPot" HeaderText="Suma pot" ReadOnly="True" 
                        SortExpression="UkupnoPot"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="UkupnoSuma" HeaderText="Saldo" ReadOnly="True" 
                        SortExpression="UkupnoSuma"><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                </Columns>
            </asp:GridView>
            <asp:Button ID="Button3" runat="server" Text="Dodaj novu promjenu" OnClick="Button3_Click" />
            <br />
        </asp:View>
        <asp:View ID="vRate" runat="server">
            Plaćanje u ratama:<asp:SqlDataSource ID="SqlDataSource7" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                SelectCommand="SELECT [RataID], [PartijaID], [Datum], [Iznos], [Napomena] FROM [Rata] WHERE ([PartijaID] = @PartijaID)">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="PartijaID" 
                        QueryStringField="ID" Type="Int64" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView6" runat="server" AutoGenerateColumns="False" 
                DataKeyNames="RataID" DataSourceID="SqlDataSource7">
                <Columns>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:d}" HeaderText="Datum" 
                        SortExpression="Datum" ApplyFormatInEditMode="True"><ItemStyle Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="Iznos" DataFormatString="{0:0.00}" 
                        HeaderText="Iznos" SortExpression="Iznos"><ItemStyle Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="Napomena" HeaderText="Napomena" 
                        SortExpression="Napomena"><ItemStyle Width="200px" /></asp:BoundField>
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowEditButton="True" 
                        UpdateText="Prihvati" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SqlDataSource8" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                InsertCommand="PopuniRate" InsertCommandType="StoredProcedure" 
                SelectCommand="SELECT GETDATE() AS Datum, 0 AS BrojRata, 1 AS Period">
                <InsertParameters>
                    <asp:QueryStringParameter Name="PartijaID" QueryStringField="ID" Type="Int64" />
                    <asp:ControlParameter ControlID="txtPocetniDatum" DefaultValue="Date()" 
                        Name="PocetniDatum" PropertyName="Text" Type="DateTime" />
                    <asp:ControlParameter ControlID="txtBrojRata" DefaultValue="0" Name="BrojRata" 
                        PropertyName="Text" Type="Int32" />
                    <asp:ControlParameter ControlID="txtPeriod" DefaultValue="1" 
                        Name="PeriodOtplate" PropertyName="Text" Type="Int32" />
                </InsertParameters>
            </asp:SqlDataSource>
            <br />
            Početni datum:&nbsp;
            <asp:TextBox ID="txtPocetniDatum" runat="server"></asp:TextBox>
            &nbsp;&nbsp;&nbsp; Broj rata:&nbsp;&nbsp;
            <asp:TextBox ID="txtBrojRata" runat="server"></asp:TextBox>
            &nbsp;&nbsp; Period:&nbsp;&nbsp;
            <asp:TextBox ID="txtPeriod" runat="server"></asp:TextBox>
            &nbsp;&nbsp;
            <asp:Button ID="Button4" runat="server" Text="Formiraj rate" OnClick="Button4_Click" />
            <br />
        </asp:View>
        <asp:View ID="vTroskovnikAdv" runat="server">
            <asp:SqlDataSource ID="SqlDataSource13" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                SelectCommand="SELECT Kartica.Datum, Kartica.KontoBroj, Kartica.OpisPromjene, KontniPlan.Naziv, COALESCE (Kartica.Dug, 0) - COALESCE (Kartica.Pot, 0) AS Iznos FROM Kartica INNER JOIN KontniPlan ON Kartica.KontoBroj = KontniPlan.KontoBroj WHERE (Kartica.PartijaID = @ID) AND (KontniPlan.TroskovnikID = 1)">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource14" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                SelectCommand="SELECT SUM(Dug-Pot) AS UkupnoSuma
FROM Kartica JOIN KontniPlan ON Kartica.KontoBroj = KontniPlan.KontoBroj WHERE PartijaID = @ID AND KontniPlan.TroskovnikID = 1">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView13" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataSourceID="SqlDataSource13" 
                Width="706px">
                <Columns>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:d}" HeaderText="Datum" 
                        SortExpression="Datum"><ItemStyle Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="KontoBroj" HeaderText="Konto" 
                        SortExpression="KontoBroj"><ItemStyle Width="80px" /></asp:BoundField>
                    <asp:BoundField DataField="OpisPromjene" HeaderText="Opis troška" 
                        SortExpression="OpisPromjene"><ItemStyle Width="150px" /></asp:BoundField>
                    <asp:BoundField DataField="Iznos" DataFormatString="{0:0.00}" 
                        HeaderText="Iznos" ReadOnly="True" SortExpression="Iznos"><ItemStyle HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                </Columns>
            </asp:GridView>
            <asp:GridView ID="GridView14" runat="server" AutoGenerateColumns="False" 
                BorderStyle="None" BorderWidth="0px" DataSourceID="SqlDataSource14" 
                GridLines="None">
                <Columns>
                    <asp:BoundField DataField="UkupnoSuma" HeaderText="Suma" ReadOnly="True" 
                        SortExpression="UkupnoSuma" DataFormatString="{0:0.00}"><HeaderStyle HorizontalAlign="Right" /><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="430px" /></asp:BoundField>
                </Columns>
            </asp:GridView>
            <asp:Button ID="Button5" runat="server" Text="Štampaj troškovnik" OnClick="Button5_Click" />
        </asp:View>
        <asp:View ID="View2" runat="server">
            <asp:SqlDataSource ID="SqlDataSource15" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                SelectCommand="SELECT Kartica.Datum, Kartica.KontoBroj, Kartica.OpisPromjene, KontniPlan.Naziv, COALESCE (Kartica.Dug, 0) - COALESCE (Kartica.Pot, 0) AS Iznos FROM Kartica INNER JOIN KontniPlan ON Kartica.KontoBroj = KontniPlan.KontoBroj WHERE (Kartica.PartijaID = @ID) AND (KontniPlan.TroskovnikID = 2)">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource16" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                SelectCommand="SELECT SUM(Dug-Pot) AS UkupnoSuma
FROM Kartica JOIN KontniPlan ON Kartica.KontoBroj = KontniPlan.KontoBroj WHERE PartijaID = @ID AND KontniPlan.TroskovnikID =2">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView15" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataSourceID="SqlDataSource15" 
                Width="706px">
                <Columns>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:d}" HeaderText="Datum" 
                        SortExpression="Datum"><ItemStyle Width="100px" /></asp:BoundField>
                    <asp:BoundField DataField="KontoBroj" HeaderText="Konto" 
                        SortExpression="KontoBroj"><ItemStyle Width="80px" /></asp:BoundField>
                    <asp:BoundField DataField="OpisPromjene" HeaderText="Opis troška" 
                        SortExpression="OpisPromjene"><ItemStyle Width="150px" /></asp:BoundField>
                    <asp:BoundField DataField="Iznos" DataFormatString="{0:0.00}" 
                        HeaderText="Iznos" ReadOnly="True" SortExpression="Iznos"><ItemStyle HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                </Columns>
            </asp:GridView>
            <asp:GridView ID="GridView16" runat="server" AutoGenerateColumns="False" 
                BorderStyle="None" BorderWidth="0px" DataSourceID="SqlDataSource16" 
                GridLines="None">
                <Columns>
                    <asp:BoundField DataField="UkupnoSuma" DataFormatString="{0:0.00}" 
                        HeaderText="Suma" ReadOnly="True" SortExpression="UkupnoSuma"><HeaderStyle HorizontalAlign="Right" /><ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="430px" /></asp:BoundField>
                </Columns>
            </asp:GridView>
            <asp:Button ID="Button6" runat="server" Text="Štampaj troškovnik" OnClick="Button6_Click" />
        </asp:View>
        <asp:View ID="vFajlovi" runat="server">
        
            <asp:GridView ID="GridView17" runat="server" AutoGenerateColumns="False">
                <Columns>
                    <asp:HyperLinkField DataNavigateUrlFields="path" DataTextField="Ime fajla" HeaderText="Ime fajla" Target="_blank" Text="{0}" />
                    <asp:BoundField DataField="Datum" HeaderText="Datum" SortExpression="Datum" />
                </Columns>
            </asp:GridView>
        
        </asp:View>
        <asp:View ID="vDuznik" runat="server">
            <asp:SqlDataSource ID="SqlDataSourceDuznik" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                SelectCommand="SELECT Duznik.*, Preduzece.Naziv as PreduzeceNaziv FROM [Duznik] LEFT OUTER JOIN Preduzece ON Duznik.PreduzeceID = Preduzece.PreduzeceID WHERE ([DuznikID] = (SELECT DuznikID FROM Partija WHERE PartijaID = @ID))" >
                <SelectParameters>
                    <asp:QueryStringParameter Name="ID" QueryStringField="ID" Type="Int64" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
                DataKeyNames="DuznikID" DataSourceID="SqlDataSourceDuznik" Height="50px" 
                Width="353px">
                <Fields>
                    <asp:BoundField DataField="DuznikID" HeaderText="ID" InsertVisible="False" 
                        ReadOnly="True" SortExpression="DuznikID" />
                    <asp:BoundField DataField="ZavedenKodPov" HeaderText="Zaveden kod pov." 
                        SortExpression="ZavedenKodPov" />
                    <asp:BoundField DataField="Ime" HeaderText="Ime" SortExpression="Ime" />
                    <asp:BoundField DataField="Mjesto" HeaderText="Mjesto" 
                        SortExpression="Mjesto" />
                    <asp:BoundField DataField="Reon" HeaderText="Reon" SortExpression="Reon" />
                    <asp:BoundField DataField="Adresa" HeaderText="Adresa" 
                        SortExpression="Adresa" />
                    <asp:BoundField DataField="Prebivaliste" HeaderText="Prebivalište" SortExpression="Prebivaliste" />
                    <asp:TemplateField HeaderText="JMBG" SortExpression="JMBG">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" MaxLength="13" 
                                Text='<%# Bind("JMBG") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" 
                                Text='<%# Bind("JMBG", "{0:#############}") %>'></asp:TextBox>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" 
                                Text='<%# Bind("JMBG", "{0:#############}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="RegBr" HeaderText="Reg br." SortExpression="RegBr" />
                    <asp:BoundField DataField="LicniBroj" HeaderText="Lični broj" 
                        SortExpression="LicniBroj" />
                    <asp:TemplateField HeaderText="Zaposlen kod" SortExpression="PreduzeceID">
                        <EditItemTemplate>
                            <asp:DropDownList ID="DropDownList1" runat="server" 
                                DataSourceID="SqlDataSourcePreduzece" DataTextField="Naziv" 
                                DataValueField="PreduzeceID" SelectedValue='<%# Bind("PreduzeceID") %>'>
                            </asp:DropDownList>
                            <asp:SqlDataSource ID="SqlDataSourcePreduzece" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT [PreduzeceID], [Naziv]
                                 FROM [Preduzece]
                                UNION ALL
                                select null, null
                                 ORDER BY [Naziv]">
                            </asp:SqlDataSource>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("PreduzeceID") %>'></asp:TextBox>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("PreduzeceNaziv") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CheckBoxField DataField="Nepoznat" HeaderText="Nepoznat" 
                        SortExpression="Nepoznat" />
                    <asp:CheckBoxField DataField="Umro" HeaderText="Umro" SortExpression="Umro" />
                    <asp:CheckBoxField DataField="Penzioner" HeaderText="Penzioner" 
                        SortExpression="Penzioner" />
                    <asp:CheckBoxField DataField="PravnoLice" HeaderText="Pravno lice" 
                        SortExpression="PravnoLice" />
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Dodaj" NewText="Novi" SelectText="Označi" ShowDeleteButton="False" 
                        ShowEditButton="False" UpdateText="Potvrdi" />
                </Fields>
            </asp:DetailsView>
            <br />
            <asp:Button ID="Button7" runat="server" OnClick="Button7_Click" Text="Nova partija" />
            <asp:SqlDataSource ID="SqlDataSource23" runat="server" ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" DataSourceMode="DataReader" SelectCommand="NapraviNovuPartijuOdPostojece" SelectCommandType="StoredProcedure" UpdateCommand="NapraviNovuPartijuOdPostojece" UpdateCommandType="StoredProcedure">
                <SelectParameters>
                    <asp:QueryStringParameter Name="PartijaID" QueryStringField="ID" Type="Int32" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter Name="PartijaID" Type="Int32" />
                </UpdateParameters>
            </asp:SqlDataSource>
        </asp:View>
    </asp:MultiView>
    <br />
    </asp:Content>
