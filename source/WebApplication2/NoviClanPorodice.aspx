<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NoviClanPorodice.aspx.cs" Inherits="WebApplication2.NoviClanPorodice" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
    ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
    DeleteCommand="DELETE FROM [ClanPorodice] WHERE [ClanPorodiceID] = @ClanPorodiceID" 
    InsertCommand="INSERT INTO [ClanPorodice] ([Ime], [JMBG], [LicniBroj], [PreduzeceID], [Nepoznat], [Umro], [Penzioner], [DuznikID]) VALUES (@Ime, @JMBG, @LicniBroj, @PreduzeceID, @Nepoznat, @Umro, @Penzioner, @DuznikID)" 
    SelectCommand="SELECT * FROM [ClanPorodice] WHERE ([DuznikID] = @DuznikID)" 
    UpdateCommand="UPDATE [ClanPorodice] SET [Ime] = @Ime, [JMBG] = @JMBG, [LicniBroj] = @LicniBroj, [PreduzeceID] = @PreduzeceID, [Nepoznat] = @Nepoznat, [Umro] = @Umro, [Penzioner] = @Penzioner, [DuznikID] = @DuznikID WHERE [ClanPorodiceID] = @ClanPorodiceID">
    <DeleteParameters>
        <asp:Parameter Name="ClanPorodiceID" Type="Int64" />
    </DeleteParameters>
    <InsertParameters>
        <asp:Parameter Name="Ime" Type="String" />
        <asp:Parameter Name="JMBG" Type="String" />
        <asp:Parameter Name="LicniBroj" Type="String" />
        <asp:Parameter Name="PreduzeceID" Type="Int64" />
        <asp:Parameter Name="Nepoznat" Type="Boolean" />
        <asp:Parameter Name="Umro" Type="Boolean" />
        <asp:Parameter Name="Penzioner" Type="Boolean" />
        <asp:QueryStringParameter Name="DuznikID" QueryStringField="ID" Type="Int64" />
    </InsertParameters>
    <SelectParameters>
        <asp:QueryStringParameter Name="DuznikID" QueryStringField="ID" Type="Int64" />
    </SelectParameters>
    <UpdateParameters>
        <asp:Parameter Name="Ime" Type="String" />
        <asp:Parameter Name="JMBG" Type="String" />
        <asp:Parameter Name="LicniBroj" Type="String" />
        <asp:Parameter Name="PreduzeceID" Type="Int64" />
        <asp:Parameter Name="Nepoznat" Type="Boolean" />
        <asp:Parameter Name="Umro" Type="Boolean" />
        <asp:Parameter Name="Penzioner" Type="Boolean" />
        <asp:Parameter Name="DuznikID" Type="Int64" />
        <asp:Parameter Name="ClanPorodiceID" Type="Int64" />
    </UpdateParameters>
</asp:SqlDataSource>
<asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
    DataKeyNames="ClanPorodiceID" DataSourceID="SqlDataSource2" 
    DefaultMode="Insert" Height="50px" Width="125px">
    <Fields>
        <asp:BoundField DataField="Ime" HeaderText="Ime" SortExpression="Ime" />
        <asp:BoundField DataField="JMBG" HeaderText="JMBG" SortExpression="JMBG" />
        <asp:BoundField DataField="LicniBroj" HeaderText="LicniBroj" 
            SortExpression="LicniBroj" />
        <asp:BoundField DataField="PreduzeceID" HeaderText="PreduzeceID" 
            SortExpression="PreduzeceID" />
        <asp:CheckBoxField DataField="Nepoznat" HeaderText="Nepoznat" 
            SortExpression="Nepoznat" />
        <asp:CheckBoxField DataField="Umro" HeaderText="Umro" SortExpression="Umro" />
        <asp:CheckBoxField DataField="Penzioner" HeaderText="Penzioner" 
            SortExpression="Penzioner" />
        <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
            InsertText="Dodaj" NewText="Novi" SelectText="Označi" ShowInsertButton="True" 
            UpdateText="Izmijeni" />
    </Fields>
</asp:DetailsView>
</asp:Content>
