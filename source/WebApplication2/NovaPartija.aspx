<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NovaPartija.aspx.cs" Inherits="WebApplication2.NovaPartija" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
        DeleteCommand="DELETE FROM [Partija] WHERE [PartijaID] = @PartijaID" 
        InsertCommand="INSERT INTO [Partija] ([DuznikID], [BrojPartije], [ResenjeBroj], [SudID], [DugOd], [DugDo], [IznosDuga], [AdvTarifa], [SudskeTakse], [TrenutniDug], [PlatioIznos], [PredatoDana], [DonetoDana], [PrimioDana], [Napomena], [Platio], [Obustavljen], [Storniran], [Fakturisano], [FakturisanoProcenat], [SpojenUIBroj], [DostavaUredna], [PoslatNaBlagajnu], [PlatioOsnovniDug], [Prigovor], [IVb], [Pb], [Popis], [Procena], [Prodaja], [Zakljucena]) VALUES (@DuznikID, CASE WHEN @BrojPartije is null THEN dbo.dajNoviBrojPartije() else @BrojPartije end, @ResenjeBroj, @SudID, @DugOd, @DugDo, @IznosDuga, @AdvTarifa, @SudskeTakse, @TrenutniDug, @PlatioIznos, @PredatoDana, @DonetoDana, @PrimioDana, @Napomena, @Platio, @Obustavljen, @Storniran, @Fakturisano, @FakturisanoProcenat, @SpojenUIBroj, @DostavaUredna, @PoslatNaBlagajnu, @PlatioOsnovniDug, @Prigovor, @IVb, @Pb, @Popis, @Procena, @Prodaja, @Zakljucena)" 
        SelectCommand="SELECT Partija.*, Sud.Naziv as SudNaziv FROM [Partija] join Sud on Partija.SudID = Sud.SudID WHERE ([PartijaID] = @PartijaID)" 
        
        
        UpdateCommand="UPDATE [Partija] SET [DuznikID] = @DuznikID, [BrojPartije] = @BrojPartije, [ResenjeBroj] = @ResenjeBroj, [SudID] = @SudID, [DugOd] = @DugOd, [DugDo] = @DugDo, [IznosDuga] = @IznosDuga, [AdvTarifa] = @AdvTarifa, [SudskeTakse] = @SudskeTakse, [TrenutniDug] = @TrenutniDug, [PlatioIznos] = @PlatioIznos, [PredatoDana] = @PredatoDana, [DonetoDana] = @DonetoDana, [PrimioDana] = @PrimioDana, [Napomena] = @Napomena, [Platio] = @Platio, [Obustavljen] = @Obustavljen, [Storniran] = @Storniran, [Fakturisano] = @Fakturisano, [FakturisanoProcenat] = @FakturisanoProcenat, [SpojenUIBroj] = @SpojenUIBroj, [DostavaUredna] = @DostavaUredna, [PoslatNaBlagajnu] = @PoslatNaBlagajnu, [PlatioOsnovniDug] = @PlatioOsnovniDug, [Prigovor] = @Prigovor, [IVb] = @IVb, [Pb] = @Pb, [Popis] = @Popis, [Procena] = @Procena, [Prodaja] = @Prodaja, [Zakljucena] = @Zakljucena WHERE [PartijaID] = @PartijaID">
        <DeleteParameters>
            <asp:Parameter Name="PartijaID" Type="Int64" />
        </DeleteParameters>
        <InsertParameters>
            <asp:QueryStringParameter Name="DuznikID" QueryStringField="DuznikID" 
                Type="Int64" />
            <asp:Parameter Name="BrojPartije" Type="String" />
            <asp:Parameter Name="ResenjeBroj" Type="String" />
            <asp:Parameter Name="SudID" Type="Int64" />
            <asp:Parameter DbType="Date" Name="DugOd" />
            <asp:Parameter DbType="Date" Name="DugDo" />
            <asp:Parameter Name="IznosDuga" Type="Decimal" />
            <asp:Parameter Name="AdvTarifa" Type="Decimal" />
            <asp:Parameter Name="SudskeTakse" Type="Decimal" />
            <asp:Parameter Name="TrenutniDug" Type="Decimal" />
            <asp:Parameter Name="PlatioIznos" Type="Decimal" />
            <asp:Parameter DbType="Date" Name="PredatoDana" />
            <asp:Parameter DbType="Date" Name="DonetoDana" />
            <asp:Parameter DbType="Date" Name="PrimioDana" />
            <asp:Parameter Name="Napomena" Type="String" />
            <asp:Parameter Name="Platio" Type="Boolean" />
            <asp:Parameter Name="Obustavljen" Type="Boolean" />
            <asp:Parameter Name="Storniran" Type="Boolean" />
            <asp:Parameter Name="Fakturisano" Type="Boolean" />
            <asp:Parameter Name="FakturisanoProcenat" Type="Decimal" />
            <asp:Parameter Name="SpojenUIBroj" Type="String" />
            <asp:Parameter Name="DostavaUredna" Type="Boolean" />
            <asp:Parameter Name="PoslatNaBlagajnu" Type="Boolean" />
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
            <asp:QueryStringParameter Name="PartijaID" QueryStringField="ID" Type="Int64" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="DuznikID" Type="Int64" />
            <asp:Parameter Name="BrojPartije" Type="String" />
            <asp:Parameter Name="ResenjeBroj" Type="String" />
            <asp:Parameter Name="SudID" Type="Int64" />
            <asp:Parameter DbType="Date" Name="DugOd" />
            <asp:Parameter DbType="Date" Name="DugDo" />
            <asp:Parameter Name="IznosDuga" Type="Decimal" />
            <asp:Parameter Name="AdvTarifa" Type="Decimal" />
            <asp:Parameter Name="SudskeTakse" Type="Decimal" />
            <asp:Parameter Name="TrenutniDug" Type="Decimal" />
            <asp:Parameter Name="PlatioIznos" Type="Decimal" />
            <asp:Parameter DbType="Date" Name="PredatoDana" />
            <asp:Parameter DbType="Date" Name="DonetoDana" />
            <asp:Parameter DbType="Date" Name="PrimioDana" />
            <asp:Parameter Name="Napomena" Type="String" />
            <asp:Parameter Name="Platio" Type="Boolean" />
            <asp:Parameter Name="Obustavljen" Type="Boolean" />
            <asp:Parameter Name="Storniran" Type="Boolean" />
            <asp:Parameter Name="Fakturisano" Type="Boolean" />
            <asp:Parameter Name="FakturisanoProcenat" Type="Decimal" />
            <asp:Parameter Name="SpojenUIBroj" Type="String" />
            <asp:Parameter Name="DostavaUredna" Type="Boolean" />
            <asp:Parameter Name="PoslatNaBlagajnu" Type="Boolean" />
            <asp:Parameter Name="PlatioOsnovniDug" Type="Boolean" />
            <asp:Parameter Name="Prigovor" Type="Boolean" />
            <asp:Parameter Name="IVb" Type="String" />
            <asp:Parameter Name="Pb" Type="String" />
            <asp:Parameter Name="Popis" Type="Boolean" />
            <asp:Parameter Name="Procena" Type="Boolean" />
            <asp:Parameter Name="Prodaja" Type="Boolean" />
            <asp:Parameter Name="Zakljucena" Type="Boolean" />
            <asp:Parameter Name="PartijaID" Type="Int64" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
        DataKeyNames="PartijaID" DataSourceID="SqlDataSource1" Height="50px" 
        Width="360px" DefaultMode="Insert">
        <Fields>
            <asp:BoundField DataField="BrojPartije" HeaderText="Broj partije" 
                SortExpression="BrojPartije" />
            <asp:BoundField DataField="ResenjeBroj" HeaderText="I Broj" 
                SortExpression="ResenjeBroj" />
            <asp:TemplateField HeaderText="Izvršni organ" SortExpression="SudID">
                <EditItemTemplate>
                    <asp:DropDownList ID="DropDownList2" runat="server" 
                        DataSourceID="SqlDataSource2" DataTextField="Column1" DataValueField="SudID" 
                        SelectedValue='<%# Bind("SudID") %>'>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                        SelectCommand="SELECT SudID, Naziv + '; ' + Mjesto from Sud">
                    </asp:SqlDataSource>
                </EditItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("SudNaziv") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="DugOd" HeaderText="Dug od" SortExpression="DugOd" />
            <asp:BoundField DataField="DugDo" HeaderText="Dug do" SortExpression="DugDo" />
            <asp:BoundField DataField="AdvTarifa" HeaderText="Adv. tarifa" 
                SortExpression="AdvTarifa" />
            <asp:BoundField DataField="SudskeTakse" HeaderText="Sudske takse" 
                SortExpression="SudskeTakse" />
            <asp:BoundField DataField="PredatoDana" HeaderText="Predato dana" 
                SortExpression="PredatoDana" />
            <asp:BoundField DataField="DonetoDana" HeaderText="Doneto dana" 
                SortExpression="DonetoDana" />
            <asp:BoundField DataField="PrimioDana" HeaderText="Primio dana" 
                SortExpression="PrimioDana" />
            <asp:BoundField DataField="Napomena" HeaderText="Napomena" 
                SortExpression="Napomena" />
            <asp:CheckBoxField DataField="Platio" HeaderText="Platio" 
                SortExpression="Platio" />
            <asp:CheckBoxField DataField="Obustavljen" HeaderText="Obustavljen" 
                SortExpression="Obustavljen" />
            <asp:CheckBoxField DataField="Storniran" HeaderText="Storniran" 
                SortExpression="Storniran" />
            <asp:CheckBoxField DataField="Fakturisano" HeaderText="Fakturisano" 
                SortExpression="Fakturisano" />
            <asp:BoundField DataField="FakturisanoProcenat" HeaderText="Fakturisano %" 
                SortExpression="FakturisanoProcenat" />
            <asp:BoundField DataField="SpojenUIBroj" HeaderText="Spojen u I Broj" 
                SortExpression="SpojenUIBroj" />
            <asp:CheckBoxField DataField="DostavaUredna" HeaderText="Dostava uredna" 
                SortExpression="DostavaUredna" />
            <asp:CheckBoxField DataField="PoslatNaBlagajnu" HeaderText="Poslat na blagajnu" 
                SortExpression="PoslatNaBlagajnu" />
            <asp:CheckBoxField DataField="PlatioOsnovniDug" HeaderText="Platio osnovni dug" 
                SortExpression="PlatioOsnovniDug" />
            <asp:CheckBoxField DataField="Prigovor" HeaderText="Prigovor" 
                SortExpression="Prigovor" />
            <asp:BoundField DataField="IVb" HeaderText="IV Broj" SortExpression="IVb" />
            <asp:BoundField DataField="Pb" HeaderText="P Broj" SortExpression="Pb" />
            <asp:CheckBoxField DataField="Popis" HeaderText="Popis" 
                SortExpression="Popis" />
            <asp:CheckBoxField DataField="Procena" HeaderText="Procjena" 
                SortExpression="Procena" />
            <asp:CheckBoxField DataField="Prodaja" HeaderText="Prodaja" 
                SortExpression="Prodaja" />
            <asp:CheckBoxField DataField="Zakljucena" HeaderText="Zaključena" 
                SortExpression="Zakljucena" />
            <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                InsertText="Dodaj" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                ShowEditButton="True" UpdateText="Izmijeni" ShowInsertButton="True" />
        </Fields>
    </asp:DetailsView>
</asp:Content>
