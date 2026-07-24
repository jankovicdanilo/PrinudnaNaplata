<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Partije.aspx.cs" Inherits="WebApplication2.Partije" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(function () {
            $("td.datefield input").datepicker({
                numberOfMonths: 3, showCurrentAtPos: 2, showButtonPanel: true, dateFormat: "dd.mm.yy."
            });
        });
        function naprednaPretraga() {
            element = document.getElementById("kriterijumipretrage");
            if (element.style.display == "block")
                element.style.display = "none";
            else
                element.style.display = "block";
        
            return false;
        }
</script>
    <style type="text/css">
        .auto-style1 {
            height: 29px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">


    Brza pretraga (po svim poljima):<br />
                <asp:TextBox ID="Sve" runat="server" Width="470px"></asp:TextBox>
            <br />
    
    <a href="#" onclick="javascript:naprednaPretraga();"><asp:label ID="pokazikriterijume" runat="server" Text="Napredna pretraga..."></asp:label></a>
    
    
    <br />
    <br />


    <table id="kriterijumipretrage" style="display:none;" >
        <tr>
            <td>
                Broj partije</td>
            <td>
                <asp:TextBox width="80" ID="BrojPartije" runat="server"></asp:TextBox>
            </td>
            <td>
                Odlaganje</td>
            <td>
                <asp:DropDownList ID="Odlaganje" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Mrtav</td>
            <td>
                <asp:DropDownList ID="Mrtav" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                I/Iv/p/ipv/mal br.</td>
            <td>
                <asp:TextBox width="80" ID="ResenjeBroj" runat="server"></asp:TextBox>
            </td>
            <td>
                Odlaganje do</td>
            <td>
                <asp:TextBox width="80" ID="OdlaganjeDoDo" CssClass="datefield" runat="server" />
            </td>
            <td>
                Poravnanje</td>
            <td>
                <asp:DropDownList ID="Poravnanje" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="auto-style1">
                Ime dužnika</td>
            <td class="auto-style1">
                <asp:TextBox width="80" ID="Ime" runat="server"></asp:TextBox>
            </td>
            <td class="auto-style1">
                Odbačen</td>
            <td class="auto-style1">
                <asp:DropDownList ID="Odbacen" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="auto-style1">
                Izvršno rješenje suda</td>
            <td class="auto-style1">
                <asp:DropDownList ID="IzvrsnoResenjeSuda" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Nadl. organ</td>
            <td>
                <asp:SqlDataSource ID="SudDropdownSqlDataSource" runat="server" ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT 0 AS SudID, 'Prikaži sve' AS KratakNaziv UNION ALL SELECT [SudID], [KratakNaziv] FROM [Sud]"></asp:SqlDataSource>
                <asp:DropDownList ID="SudDropdownList" runat="server" DataSourceID="SudDropdownSqlDataSource"
                                                 DataTextField="KratakNaziv" DataValueField="SudID"></asp:DropDownList>
            </td>
            <td>
                Prekinut</td>
            <td>
                <asp:DropDownList ID="Prekinut" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Prvostepena presuda</td>
            <td>
                <asp:DropDownList ID="PrvostepenaPresuda" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Predato dana</td>
            <td>
                <asp:TextBox width="80" ID="PredatoDanaOd" CssClass="datefield" runat="server" />
                <asp:TextBox width="80" ID="PredatoDanaDo" CssClass="datefield" runat="server" />
            </td>
            <td>
                Odbijen</td>
            <td>
                <asp:DropDownList ID="Odbijen" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Žalba</td>
            <td>
                <asp:DropDownList ID="Zalba" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Donijeto dana</td>
            <td>
                <asp:TextBox width="80" ID="DonijetoDanaOd" CssClass="datefield" runat="server" />
                <asp:TextBox width="80" ID="DonijetoDanaDo" CssClass="datefield" runat="server" />
            </td>
            <td>
                Obustavljen</td>
            <td>
                <asp:DropDownList ID="Obustavljen" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Drugostepena presuda</td>
            <td>
                <asp:DropDownList ID="DrugostepenaPresuda" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>

        <tr>
            <td>
                Dug prema pov. &gt;</td>
            <td>
                <asp:TextBox width="80" ID="DugPov" runat="server"></asp:TextBox>
            </td>
            <td>
                Prigovor usvojen</td>
            <td>
                <asp:DropDownList ID="PrigovorUsvojen" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Izvršno dana</td>
            <td>
                <asp:TextBox width="80" ID="IzvrsnoDanaOd" CssClass="datefield" runat="server" />
                <asp:TextBox width="80" ID="IzvrsnoDanaDo" CssClass="datefield" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                Dug prema adv. &gt;</td>
            <td>
                <asp:TextBox width="80" ID="DugAdv" runat="server"></asp:TextBox>
            </td>
            <td>
                Prigovor odbijen</td>
            <td>
                <asp:DropDownList ID="PrigovorOdbijen" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Zaključak/Nalog</td>
            <td>
                <asp:DropDownList ID="ZakljucakNalog" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Ukupan dug &gt;</td>
            <td>
                <asp:TextBox width="80" ID="UkupanDug" runat="server"></asp:TextBox>
            </td>
            <td>
                Prigovor odbačen</td>
            <td>
                <asp:DropDownList ID="PrigovorOdbacen" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Nisu postupili po zaključku/nalogu</td>
            <td>
                <asp:DropDownList ID="ZakljucakNalogNisuPostupili" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Zaveden kod pov</td>
            <td>
                <asp:TextBox width="80" ID="ZavedenKodPov" runat="server"></asp:TextBox>
            </td>
            <td>
                Fakturisano povjeriocu</td>
            <td>
                <asp:DropDownList ID="Fakturisano" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Izvršenje po presudi/rješenju</td>
            <td>
                <asp:DropDownList ID="IzvrsenjePoPresudi" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Prav./Fiz. lica</td>
            <td>
                <asp:DropDownList ID="PravnaFizickaLica" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Pravna lica</asp:ListItem>
                    <asp:ListItem Value="0">Fizička lica</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Fakturisano Povjeriocu %</td>
            <td>
                <asp:TextBox width="80" ID="FakturisanoProcenat" runat="server"></asp:TextBox>
            </td>
            <td>
                Uplatio</td>
            <td>
                <asp:TextBox width="80" ID="Uplatio" runat="server"></asp:TextBox>
            </td>
        </tr>


        <tr>
            <td>
                Javna objava</td>
            <td>
                <asp:DropDownList ID="JavnaObjava" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>            <td>
                Prigovor</td>
            <td>
                <asp:DropDownList ID="Prigovor" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Fakturisati</td>
            <td>
                <asp:DropDownList ID="Fakturisati" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Popis</td>
            <td>
                <asp:DropDownList ID="Popis" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Ne fakturisati</td>
            <td>
                <asp:DropDownList ID="NeFakturisati" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="auto-style1">
                </td>
            <td class="auto-style1">
                </td>
            <td class="auto-style1">
                Procjena</td>
            <td class="auto-style1">
                <asp:DropDownList ID="Procjena" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                BrojProfakture</td>
            <td>
                <asp:TextBox width="80" ID="BrojProfakture" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Prodaja</td>
            <td>
                <asp:DropDownList ID="Prodaja" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                DatumProfakture</td>
            <td>
                <asp:TextBox width="80" ID="DatumProfaktureOd" CssClass="datefield" runat="server" />
                <asp:TextBox width="80" ID="DatumProfaktureDo" CssClass="datefield" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Nema pokretne imovine</td>
            <td>
                <asp:DropDownList ID="NemaPokretneImovine" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                BrojFakture</td>
            <td>
                <asp:TextBox width="80" ID="BrojFakture" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Zaključena</td>
            <td>
                <asp:DropDownList ID="Zakljucena" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                DatumFakture</td>
            <td class="auto-style1">
                <asp:TextBox width="80" ID="DatumFaktureOd" CssClass="datefield" runat="server" />
                <asp:TextBox width="80" ID="DatumFaktureDo" CssClass="datefield" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td colspan="2">
                Promjena sredstva izvršenja predložena na</td>
            <td class="auto-style1">
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;&nbsp;&nbsp;
                Pokretnoj imovini</td>
            <td class="auto-style1">
                <asp:DropDownList ID="PredlPokrImovina" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;&nbsp;&nbsp;
                Nepokretnoj imovini</td>
            <td class="auto-style1">
                <asp:DropDownList ID="PredlNepokImovina" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Hipoteka kod katastra</td>
            <td class="auto-style1">
                <asp:DropDownList ID="Hipoteka" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Nekretnina</td>
            <td>
                <asp:DropDownList ID="Nekretnina" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Vozilo</td>
            <td>
                <asp:DropDownList ID="Vozilo" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Zaposlen</td>
            <td>
                <asp:DropDownList ID="Zaposlen" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                Penzioner</td>
            <td>
                <asp:DropDownList ID="Penzioner" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        </table>
    <asp:Button ID="Button1" runat="server" Text="Prikaži" OnClick="Button1_Click" />
    &nbsp;
    <asp:Button ID="Button2" runat="server" Text="Eksport u Excel" OnClick="Button2_Click" />
    .&nbsp;
    <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Novi dužnik i partija" />
    <br />
    <asp:SqlDataSource ID="SqlDataSource4" runat="server" CancelSelectOnNullParameter="False" ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="TraziPartijeSvaPolja" SelectCommandType="StoredProcedure" UpdateCommand="UpdatePartijaBrzo" UpdateCommandType="StoredProcedure">
        <SelectParameters>
            <asp:ControlParameter ControlID="BrojPartije" ConvertEmptyStringToNull="False" Name="BrojPartije" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="ResenjeBroj" ConvertEmptyStringToNull="False" Name="ResenjeBroj" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="Ime" DefaultValue="" Name="Ime" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="SudDropdownList" DefaultValue="0" Name="SudID" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="PredatoDanaOd" DefaultValue="" Name="PredatoDanaOd" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="PredatoDanaDo" Name="PredatoDanaDo" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="DonijetoDanaOd" Name="DonijetoDanaOd" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="DonijetoDanaDo" Name="DonijetoDanaDo" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="UkupanDug" Name="UkupanDug" PropertyName="Text" Type="Decimal" />
            <asp:ControlParameter ControlID="DugAdv" Name="DugAdv" PropertyName="Text" Type="Decimal" />
            <asp:ControlParameter ControlID="DugPov" Name="DugPov" PropertyName="Text" Type="Decimal" />
            <asp:ControlParameter ControlID="ZavedenKodPov" ConvertEmptyStringToNull="False" DefaultValue="" Name="ZavedenKodPov" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="PravnaFizickaLica" DefaultValue="-1" Name="PravnoFizicko" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Odlaganje" DefaultValue="-1" Name="Odlaganje" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="OdlaganjeDoDo" DefaultValue="" Name="OdlaganjeDo" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="Odbacen" DefaultValue="-1" Name="Odbacen" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Prekinut" DefaultValue="-1" Name="Prekinut" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Odbijen" DefaultValue="-1" Name="Odbijen" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Obustavljen" DefaultValue="-1" Name="Obustavljen" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="PrigovorUsvojen" DefaultValue="-1" Name="PrigovorUsvojen" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="PrigovorOdbijen" DefaultValue="-1" Name="PrigovorOdbijen" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="PrigovorOdbacen" DefaultValue="-1" Name="PrigovorOdbacen" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Fakturisano" DefaultValue="-1" Name="Fakturisano" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="FakturisanoProcenat" DefaultValue="" Name="FakturisanoProcenat" PropertyName="Text" Type="Decimal" />
            <asp:ControlParameter ControlID="Prigovor" DefaultValue="-1" Name="Prigovor" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Popis" DefaultValue="-1" Name="Popis" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Procjena" DefaultValue="-1" Name="Procjena" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Prodaja" DefaultValue="-1" Name="Prodaja" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="NemaPokretneImovine" DefaultValue="-1" Name="NemaPokretneImovine" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Zakljucena" DefaultValue="-1" Name="Zakljucena" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Mrtav" DefaultValue="-1" Name="Mrtav" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Poravnanje" DefaultValue="-1" Name="Poravnanje" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="IzvrsnoDanaOd" DefaultValue="" Name="IzvrsnoDanaOd" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="IzvrsnoDanaDo" DefaultValue="" Name="IzvrsnoDanaDo" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="ZakljucakNalog" DefaultValue="-1" Name="ZakljucakNalog" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="ZakljucakNalogNisuPostupili" DefaultValue="-1" Name="ZakljucakNalogNisuPostupili" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="IzvrsenjePoPresudi" DefaultValue="-1" Name="IzvrsenjePoPresudi" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Uplatio" DefaultValue="" Name="Uplatio" PropertyName="Text" Type="Decimal" />
            <asp:ControlParameter ControlID="Fakturisati" DefaultValue="-1" Name="Fakturisati" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="NeFakturisati" DefaultValue="-1" Name="NeFakturisati" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="BrojProfakture" DefaultValue="" Name="BrojProfakture" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="DatumProfaktureOd" Name="DatumProfaktureOd" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="DatumProfaktureDo" Name="DatumProfaktureDo" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="BrojFakture" Name="BrojFakture" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="DatumFaktureOd" Name="DatumFaktureOd" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="DatumFaktureDo" Name="DatumFaktureDo" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="Nekretnina" DefaultValue="-1" Name="Nekretnina" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Vozilo" DefaultValue="-1" Name="Vozilo" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Zaposlen" DefaultValue="-1" Name="Zaposlen" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Penzioner" DefaultValue="-1" Name="Penzioner" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="JavnaObjava" DefaultValue="-1" Name="JavnaObjava" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="IzvrsnoResenjeSuda" DefaultValue="-1" Name="IzvrsnoResenjeSuda" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="PrvostepenaPresuda" DefaultValue="-1" Name="PrvostepenaPresuda" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Zalba" DefaultValue="-1" Name="Zalba" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="DrugostepenaPresuda" DefaultValue="-1" Name="DrugostepenaPresuda" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="PredlPokrImovina" DefaultValue="-1" Name="PredlPokrImovina" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="PredlNepokImovina" DefaultValue="-1" Name="PredlNepokImovina" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Hipoteka" DefaultValue="-1" Name="Hipoteka" PropertyName="SelectedValue" Type="Int32" />
            <asp:SessionParameter DefaultValue="0" Name="KlijentID" SessionField="KlijentID" Type="Int32" />
            <asp:ControlParameter ControlID="Sve" DefaultValue="" Name="Sve" PropertyName="Text" Type="String" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="PartijaID" Type="Int32" />
            <asp:Parameter Name="ResenjeBroj" Type="String" />
            <asp:Parameter Name="IVb" Type="String" />
            <asp:Parameter Name="SudskeTakse" Type="Decimal" />
            <asp:Parameter Name="PredatoDana" Type="DateTime" />
            <asp:Parameter Name="DonetoDana" Type="DateTime" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <br />
    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="PartijaID" 
        DataSourceID="SqlDataSource4" PageSize="100">
        <Columns>
            <asp:BoundField DataField="BrojPartije" HeaderStyle-Width="50px"  ControlStyle-Width="50px" HeaderText="Broj partije" SortExpression="BrojPartije" ReadOnly="True" >
<ControlStyle Width="50px"></ControlStyle>

<HeaderStyle Width="50px"></HeaderStyle>
            </asp:BoundField>
            <asp:BoundField DataField="Ime" HeaderStyle-Width="130px" HeaderText="Dužnik"  ControlStyle-Width="130px"
                SortExpression="Ime" ReadOnly="True" >
<ControlStyle Width="130px"></ControlStyle>

<HeaderStyle Width="130px"></HeaderStyle>
            </asp:BoundField>
            <asp:BoundField DataField="ResenjeBroj" HeaderStyle-Width="70px" ControlStyle-Width="70px" HeaderText="I br." 
                SortExpression="ResenjeBroj" >
<ControlStyle Width="70px"></ControlStyle>

<HeaderStyle Width="70px"></HeaderStyle>
            </asp:BoundField>
            <asp:BoundField DataField="IVb" HeaderStyle-Width="70px" ControlStyle-Width="70px" HeaderText="IV br." SortExpression="IVb" >
<ControlStyle Width="70px"></ControlStyle>

<HeaderStyle Width="70px"></HeaderStyle>
            </asp:BoundField>
            <asp:BoundField ApplyFormatInEditMode="True" DataField="PredatoDana" HeaderStyle-Width="80px" ControlStyle-Width="80px" DataFormatString="{0:d}" HeaderText="Predato Dana" SortExpression="PredatoDana" >
<ControlStyle Width="80px"></ControlStyle>

<HeaderStyle Width="80px"></HeaderStyle>
            <ItemStyle CssClass="datefield" />
            </asp:BoundField>
            <asp:BoundField ApplyFormatInEditMode="True" DataField="DonetoDana" HeaderStyle-Width="80px" ControlStyle-Width="80px" DataFormatString="{0:d}" HeaderText="Donijeto Dana" SortExpression="DonetoDana" >
<ControlStyle Width="80px"></ControlStyle>

<HeaderStyle Width="80px"></HeaderStyle>
            <ItemStyle CssClass="datefield" />
            </asp:BoundField>
            <asp:BoundField DataField="SudskeTakse" HeaderText="Sudske Takse" HeaderStyle-Width="50px" ControlStyle-Width="50px" SortExpression="SudskeTakse" >
<ControlStyle Width="50px"></ControlStyle>

<HeaderStyle Width="50px"></HeaderStyle>
            </asp:BoundField>
            <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" HeaderStyle-Width="50px" InsertText="Dodaj" NewText="Novi" SelectText="Označi" ShowEditButton="True" UpdateText="Sačuvaj" >
<HeaderStyle Width="50px"></HeaderStyle>
            </asp:CommandField>
            <asp:HyperLinkField DataNavigateUrlFields="PartijaID" HeaderStyle-Width="50px" DataNavigateUrlFormatString="Partija.aspx?ID={0}" Text="Otvori" >
<HeaderStyle Width="50px"></HeaderStyle>
            </asp:HyperLinkField>
        </Columns>
    </asp:GridView>
    <br />
</asp:Content>
