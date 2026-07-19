<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NoviDuznikPartija.aspx.cs" Inherits="WebApplication2.NoviDuznikPartija" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 4px;
        }
        .auto-style4 {
            width: 182px;
        }
        .auto-style5 {
            width: 182px;
            height: 31px;
        }
        .auto-style6 {
            height: 31px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <asp:Label ID="lblError" runat="server" 
        style="font-weight: 700; color: #FF0000" Visible="False"></asp:Label>
    <br />
    <br />
    <table>
        <tr>
            <td class="auto-style4">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style4">
                Zaveden kod pov</td>
            <td>
                <asp:TextBox width="80" ID="ZavedenKodPov" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style4">
                Ime dužnika</td>
            <td class="auto-style1">
                <asp:TextBox width="80" ID="Ime" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style4">
                JMBG</td>
            <td>
                <asp:TextBox width="80" ID="JMBG" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style4">
                Prav./Fiz. lice</td>
            <td>
                <asp:DropDownList ID="PravnaFizickaLica" runat="server">
                    <asp:ListItem Value="true">Pravno lice</asp:ListItem>
                    <asp:ListItem Selected="True" Value="false">Fizičko lice</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="auto-style4">
                Adresa</td>
            <td class="auto-style1">
                <asp:TextBox width="80" ID="Adresa" runat="server"></asp:TextBox>
            </td>
        </tr>

        <tr>
            <td class="auto-style4">
                Mjesto</td>
            <td class="auto-style1">
                <asp:TextBox width="80" ID="Mjesto" runat="server"></asp:TextBox>
            </td>
        </tr>

        <tr>
            <td class="auto-style4">
                Prebivalište</td>
            <td class="auto-style1">
                <asp:TextBox width="80" ID="Prebivaliste" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style4">
                Nadl. organ</td>
            <td>
                <asp:SqlDataSource ID="SudDropdownSqlDataSource" runat="server" ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT 0 AS SudID, 'Prikaži sve' AS KratakNaziv UNION ALL SELECT [SudID], [KratakNaziv] FROM [Sud]"></asp:SqlDataSource>
                <asp:DropDownList ID="SudDropdownList" runat="server" DataSourceID="SudDropdownSqlDataSource"
                                                 DataTextField="KratakNaziv" DataValueField="SudID"></asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="auto-style4">
                Ukupan dug</td>
            <td>
                <asp:TextBox width="80" ID="UkupanDug" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style5">
                Dug od/do</td>
            <td class="auto-style6">
                <asp:TextBox width="80" ID="DugOd" CssClass="datefield" runat="server" />
                /<asp:TextBox width="80" ID="DugDo" CssClass="datefield" runat="server" />
            </td>
        </tr>
        </table>
    <br />
    <asp:Button ID="Button8" runat="server" OnClick="Button8_Click" Text="Napravi dužnika i partiju" />
    <br />
    <asp:SqlDataSource ID="SqlDataSource23" runat="server" ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" DataSourceMode="DataReader" SelectCommand="NapraviNovogDuznikaIPartiju" SelectCommandType="StoredProcedure" UpdateCommand="NapraviNovogDuznikaIPartiju" UpdateCommandType="StoredProcedure">
        <SelectParameters>
            <asp:ControlParameter ControlID="ZavedenKodPov" Name="ZavedenKodpov" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="Ime" Name="Ime" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="PravnaFizickaLica" Name="PravnoLice" PropertyName="SelectedValue" Type="Boolean" />
            <asp:ControlParameter ControlID="JMBG" Name="JMBG" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="Adresa" Name="Adresa" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="Mjesto" Name="Mjesto" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="Prebivaliste" Name="Prebivaliste" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="DugOd" Name="DugOd" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="DugDo" Name="DugDo" PropertyName="Text" Type="DateTime" />
            <asp:ControlParameter ControlID="UkupanDug" Name="IznosDuga" PropertyName="Text" Type="Decimal" />
            <asp:SessionParameter Name="KlijentID" SessionField="KlijentID" Type="Int32" />
            <asp:ControlParameter ControlID="SudDropdownList" Name="SudID" PropertyName="SelectedValue" Type="Int32" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="ZavedenKodpov" Type="String" />
            <asp:Parameter Name="Ime" Type="String" />
            <asp:Parameter Name="PravnoLice" Type="Boolean" />
            <asp:Parameter Name="JMBG" Type="String" />
            <asp:Parameter Name="Adresa" Type="String" />
            <asp:Parameter Name="Mjesto" Type="String" />
            <asp:Parameter Name="Prebivaliste" Type="String" />
            <asp:Parameter Name="DugOd" Type="DateTime" />
            <asp:Parameter Name="DugDo" Type="DateTime" />
            <asp:Parameter Name="IznosDuga" Type="Decimal" />
            <asp:Parameter Name="KlijentID" Type="Int32" />
            <asp:Parameter Name="SudID" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>
    </asp:Content>
