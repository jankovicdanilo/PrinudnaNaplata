<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FormiranjePartija.aspx.cs" Inherits="WebApplication2.FormiranjePartija" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table>
        <tr>
            <td>
                Zaveden kod pov.</td>
            <td>
                <asp:TextBox ID="ZavedenKodPov" runat="server"></asp:TextBox>
            </td>
            <td>
                Nepoznat</td>
            <td>
                <asp:DropDownList ID="Nepoznat" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td rowspan="10">
                <asp:MultiView ID="MultiView1" runat="server">
                    <asp:View ID="View1" runat="server">
                        <asp:Calendar ID="Calendar1" runat="server" OnSelectionChanged="Calendar1_SelectionChanged"></asp:Calendar>
                    </asp:View>
                    <asp:View ID="View2" runat="server">
                        <asp:Calendar ID="Calendar2" runat="server" OnSelectionChanged="Calendar2_SelectionChanged"></asp:Calendar>
                    </asp:View>
                </asp:MultiView>
            </td>
        </tr>
        <tr>
            <td>
                Ime</td>
            <td>
                <asp:TextBox ID="Ime" runat="server"></asp:TextBox>
            </td>
            <td>
                Umro</td>
            <td>
                <asp:DropDownList ID="Umro" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Mjesto</td>
            <td>
                <asp:TextBox ID="Mjesto" runat="server"></asp:TextBox>
            </td>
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
        <tr>
            <td>
                Reon</td>
            <td>
                <asp:TextBox ID="Reon" runat="server"></asp:TextBox>
            </td>
            <td>
                Prav./Fiz. lica</td>
            <td>
                <asp:DropDownList ID="PravnaFizicka" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Pravna lica</asp:ListItem>
                    <asp:ListItem Value="0">Fizička lica</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                Adresa</td>
            <td>
                <asp:TextBox ID="Adresa" runat="server"></asp:TextBox>
            </td>
            <td>
                Ukupan dug &gt;</td>
            <td>
                <asp:TextBox ID="UkupanDug" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                JMBG</td>
            <td>
                <asp:TextBox ID="JMBG" runat="server"></asp:TextBox>
            </td>
            <td>
                Dug prema pov. &gt;</td>
            <td>
                <asp:TextBox ID="DugPov" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                Lični broj</td>
            <td>
                <asp:TextBox ID="LicniBroj" runat="server"></asp:TextBox>
            </td>
            <td>
                Dug prema adv. &gt;</td>
            <td>
                <asp:TextBox ID="DugAdv" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                Zaposlen kod</td>
            <td>
                <asp:DropDownList ID="PreduzeceID" runat="server" DataSourceID="SqlDataSource7" 
                    DataTextField="Naziv" DataValueField="PreduzeceID" Width="200px">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource7" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT [PreduzeceID], [Naziv]
 FROM [Preduzece]
UNION ALL
select 0 as PreduzeceID, null as Naziv
UNION ALL
select -1 as PreduzeceID, '(ima)' as Naziv
UNION ALL
select -2 as PreduzeceID, '(nema)' as Naziv
ORDER BY [Naziv]"></asp:SqlDataSource>
            </td>
            <td>
                Od</td>
            <td>
                <asp:TextBox ID="DatumOd" runat="server"></asp:TextBox>
                <asp:Button ID="Button3" runat="server" Height="21px" Text="&gt;" OnClick="Button3_Click" />
            </td>
        </tr>
        <tr>
            <td>
                Označen</td>
            <td>
                <asp:DropDownList ID="Oznacen" runat="server">
                    <asp:ListItem Selected="True" Value="-1">Prikaži sve</asp:ListItem>
                    <asp:ListItem Value="1">Da</asp:ListItem>
                    <asp:ListItem Value="0">Ne</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Do</td>
            <td>
                <asp:TextBox ID="DatumDo" runat="server"></asp:TextBox>
                <asp:Button ID="Button4" runat="server" Height="21px" Text="&gt;" OnClick="Button4_Click" />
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
        </tr>
    </table>
    <asp:Button ID="Button2" runat="server" Text="Prikaži" OnClick="Button2_Click" />
    <br />
    <asp:SqlDataSource ID="SqlDataSource9" runat="server" 
        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
        SelectCommand="TraziDuznike" SelectCommandType="StoredProcedure" UpdateCommand="UPDATE Duznik SET ZavedenKodPov = @ZavedenKodPov, Ime=@Ime, Mjesto=@Mjesto
WHERE DuznikID = @DuznikID" InsertCommand="FormirajPartije" 
        InsertCommandType="StoredProcedure">
        <InsertParameters>

            <asp:ControlParameter ControlID="SetPartijaID" Direction="ReturnValue" 
                Name="returnValue" PropertyName="Text" />
            <asp:ControlParameter ControlID="PreduzeceID" DefaultValue="0" 
                Name="ZaposlenKod" PropertyName="SelectedValue" Type="String" />
            <asp:ControlParameter ControlID="Nepoznat" DefaultValue="-1" Name="Nepoznat" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="Umro" DefaultValue="-1" Name="Umro" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="Penzioner" DefaultValue="-1" Name="Penzioner" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="UkupanDug" DefaultValue="0" Name="UkupanDug" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="DugPov" DefaultValue="0" Name="DugPov" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="DugAdv" DefaultValue="0" Name="DugAdv" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="Ime" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Ime" PropertyName="Text" />
            <asp:ControlParameter ControlID="ZavedenKodPov" 
                ConvertEmptyStringToNull="False" DbType="String" DefaultValue="" 
                Name="ZavedenKodPov" PropertyName="Text" />
            <asp:ControlParameter ControlID="Adresa" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Mjesto" PropertyName="Text" />
            <asp:ControlParameter ControlID="Reon" ConvertEmptyStringToNull="False" 
                DefaultValue="" Name="Reon" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="Adresa" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Adresa" PropertyName="Text" />
            <asp:ControlParameter ControlID="JMBG" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="JMBG" PropertyName="Text" />
            <asp:ControlParameter ControlID="LicniBroj" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="LicniBroj" PropertyName="Text" />
            <asp:ControlParameter ControlID="DropDownList1" DefaultValue="" Name="SudID" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="DatumOd" ConvertEmptyStringToNull="False" 
                DefaultValue="" Name="Od" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="DatumDo" ConvertEmptyStringToNull="False" 
                Name="Do" PropertyName="Text" Type="String" />

            <asp:SessionParameter DefaultValue="" Name="KlijentID" SessionField="KlijentID" 
                Type="Int32" />
            <asp:ControlParameter ControlID="PravnaFizicka" DefaultValue="-1" 
                Name="PravnoFizicko" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Oznacen" DefaultValue="-1" Name="Oznacen" 
                PropertyName="SelectedValue" Type="Int32" />
        </InsertParameters>
        <SelectParameters>
            <asp:ControlParameter ControlID="PreduzeceID" DefaultValue="0" 
                Name="ZaposlenKod" PropertyName="SelectedValue" Type="String" />
            <asp:ControlParameter ControlID="Nepoznat" DefaultValue="-1" Name="Nepoznat" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="Umro" DefaultValue="-1" Name="Umro" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="Penzioner" DefaultValue="-1" Name="Penzioner" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="UkupanDug" DefaultValue="0" Name="UkupanDug" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="DugPov" DefaultValue="0" Name="DugPov" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="DugAdv" DefaultValue="0" Name="DugAdv" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="Ime" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Ime" PropertyName="Text" />
            <asp:ControlParameter ControlID="ZavedenKodPov" 
                ConvertEmptyStringToNull="False" DbType="String" DefaultValue="" 
                Name="ZavedenKodPov" PropertyName="Text" />
            <asp:ControlParameter ControlID="Adresa" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Mjesto" PropertyName="Text" />
            <asp:ControlParameter ControlID="Reon" ConvertEmptyStringToNull="False" 
                DefaultValue="" Name="Reon" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="Adresa" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Adresa" PropertyName="Text" />
            <asp:ControlParameter ControlID="JMBG" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="JMBG" PropertyName="Text" />
            <asp:ControlParameter ControlID="LicniBroj" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="LicniBroj" PropertyName="Text" />
            <asp:ControlParameter ControlID="DatumOd" ConvertEmptyStringToNull="False" 
                DefaultValue="" Name="Od" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="DatumDo" ConvertEmptyStringToNull="False" 
                Name="Do" PropertyName="Text" Type="String" />
            <asp:SessionParameter DefaultValue="0" Name="KlijentID" 
                SessionField="KlijentID" Type="Int32" />
            <asp:ControlParameter ControlID="PravnaFizicka" DefaultValue="-1" 
                Name="PravnoFizicko" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Oznacen" DefaultValue="-1" Name="Oznacen" 
                PropertyName="SelectedValue" Type="Int32" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="ZavedenKodPov" />
            <asp:Parameter Name="Ime" />
            <asp:Parameter Name="Mjesto" />
            <asp:Parameter Name="DuznikID" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSource10" runat="server" 
        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
        SelectCommand="SumeDuznika" SelectCommandType="StoredProcedure" UpdateCommand="UPDATE Duznik SET ZavedenKodPov = @ZavedenKodPov, Ime=@Ime, Mjesto=@Mjesto
WHERE DuznikID = @DuznikID">
        <SelectParameters>
            <asp:ControlParameter ControlID="PreduzeceID" DefaultValue="0" 
                Name="ZaposlenKod" PropertyName="SelectedValue" Type="String" />
            <asp:ControlParameter ControlID="Nepoznat" DefaultValue="-1" Name="Nepoznat" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="Umro" DefaultValue="-1" Name="Umro" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="Penzioner" DefaultValue="-1" Name="Penzioner" 
                PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="UkupanDug" DefaultValue="0" Name="UkupanDug" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="DugPov" DefaultValue="0" Name="DugPov" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="DugAdv" DefaultValue="0" Name="DugAdv" 
                PropertyName="Text" />
            <asp:ControlParameter ControlID="Ime" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Ime" PropertyName="Text" />
            <asp:ControlParameter ControlID="ZavedenKodPov" 
                ConvertEmptyStringToNull="False" DbType="String" DefaultValue="" 
                Name="ZavedenKodPov" PropertyName="Text" />
            <asp:ControlParameter ControlID="Adresa" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Mjesto" PropertyName="Text" />
            <asp:ControlParameter ControlID="Reon" ConvertEmptyStringToNull="False" 
                DefaultValue="" Name="Reon" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="Adresa" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="Adresa" PropertyName="Text" />
            <asp:ControlParameter ControlID="JMBG" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="JMBG" PropertyName="Text" />
            <asp:ControlParameter ControlID="LicniBroj" ConvertEmptyStringToNull="False" 
                DbType="String" DefaultValue="" Name="LicniBroj" PropertyName="Text" />
            <asp:ControlParameter ControlID="DatumOd" ConvertEmptyStringToNull="False" 
                DefaultValue="" Name="Od" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="DatumDo" ConvertEmptyStringToNull="False" 
                Name="Do" PropertyName="Text" Type="String" />
            <asp:SessionParameter DefaultValue="0" Name="KlijentID" 
                SessionField="KlijentID" Type="Int32" />
            <asp:ControlParameter ControlID="PravnaFizicka" DefaultValue="-1" 
                Name="PravnoFizicko" PropertyName="SelectedValue" Type="Int32" />
            <asp:ControlParameter ControlID="Oznacen" DefaultValue="-1" Name="Oznacen" 
                PropertyName="SelectedValue" Type="Int32" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="ZavedenKodPov" />
            <asp:Parameter Name="Ime" />
            <asp:Parameter Name="Mjesto" />
            <asp:Parameter Name="DuznikID" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="DuznikID" 
        DataSourceID="SqlDataSource9" PageSize="20">
        <Columns>
            <asp:BoundField DataField="ZavedenKodPov" HeaderText="Zav. kod pov." 
                SortExpression="ZavedenKodPov" />
            <asp:BoundField DataField="Ime" HeaderText="Ime" SortExpression="Ime" >
            <ItemStyle Width="180px" />
            </asp:BoundField>
            <asp:BoundField DataField="Mjesto" HeaderText="Mjesto" 
                SortExpression="Mjesto" >
            <ItemStyle Width="150px" />
            </asp:BoundField>
            <asp:BoundField DataField="UkupanDug" DataFormatString="{0:0.00}" 
                HeaderText="Ukupan dug" SortExpression="UkupanDug">
            <HeaderStyle HorizontalAlign="Right" />
            <ItemStyle HorizontalAlign="Right" />
            </asp:BoundField>
            <asp:HyperLinkField DataNavigateUrlFields="DuznikID" 
                DataNavigateUrlFormatString="Duznik.aspx?id={0}" Text="Otvori" 
                Target="_blank" />
        </Columns>
        <EmptyDataTemplate>
            Nema otvorenih dužnika.
        </EmptyDataTemplate>
    </asp:GridView>
    <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
        DataSourceID="SqlDataSource10" GridLines="None" Height="50px" Width="223px">
        <Fields>
            <asp:BoundField DataField="UkupanDug" DataFormatString="{0:#,##0.00}" 
                HeaderText="Ukupan dug:" ReadOnly="True" SortExpression="UkupanDug">
            <HeaderStyle Font-Bold="True" />
            <ItemStyle Font-Bold="True" />
            </asp:BoundField>
        </Fields>
    </asp:DetailsView>
    <asp:SqlDataSource ID="SqlDataSource17" runat="server" 
                                            
        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT SudID, Naziv + ' ' + Mjesto AS Naziv FROM Sud 
UNION ALL
select null as Naziv, null as Mjesto
ORDER BY Naziv"></asp:SqlDataSource>
    <asp:TextBox ID="SetPartijaID" runat="server"></asp:TextBox>
    <br />
    Izvršni organ:
    <asp:DropDownList ID="DropDownList1" runat="server" 
                                            DataSourceID="SqlDataSource17" 
        DataTextField="Naziv" DataValueField="SudID" 
                                            >
    </asp:DropDownList>
    <br />
    <br />
    <asp:Label ID="lbErrorKlijent" runat="server" 
        style="font-weight: 700; color: #FF0000" 
        Text="Za formiranje partija neophodno je odabrati klijenta!" Visible="False"></asp:Label>
    <br />
    <br />
    <asp:Button ID="Button1" runat="server" Text="Formiraj partije" OnClick="Button1_Click" />
    <br />
    </asp:Content>
