<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NoviDuznik.aspx.cs" Inherits="WebApplication2.NoviDuznik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
        DeleteCommand="DELETE FROM [Duznik] WHERE [DuznikID] = @DuznikID" 
        InsertCommand="INSERT INTO [Duznik] ([ZavedenKodPov], [Ime], [Mjesto], [Adresa], [JMBG], [RegBr], [LicniBroj], [PreduzeceID], [Nepoznat], [Umro], [Penzioner], [Reon], [PravnoLice]) VALUES (@ZavedenKodPov, @Ime, @Mjesto, @Adresa, @JMBG, @RegBr , @LicniBroj, @PreduzeceID, @Nepoznat, @Umro, @Penzioner, @Reon, @PravnoLice)" 
        SelectCommand="SELECT Duznik.*, Preduzece.Naziv PreduzeceNaziv FROM [Duznik] LEFT OUTER JOIN Preduzece ON Duznik.PreduzeceID = Preduzece.PreduzeceID" 
        
        
    
        
        UpdateCommand="UPDATE [Duznik] SET [ZavedenKodPov] = @ZavedenKodPov, [Ime] = @Ime, [Mjesto] = @Mjesto, [Adresa] = @Adresa, [JMBG] = @JMBG, [LicniBroj] = @LicniBroj, [PreduzeceID] = @PreduzeceID, [Nepoznat] = @Nepoznat, [Umro] = @Umro, [Penzioner] = @Penzioner, [Reon]=@Reon [PravnoLice] = @PravnoLice WHERE [DuznikID] = @DuznikID">
        <DeleteParameters>
            <asp:Parameter Name="DuznikID" Type="Int64" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="ZavedenKodPov" Type="String" />
            <asp:Parameter Name="Ime" Type="String" />
            <asp:Parameter Name="Mjesto" Type="String" />
            <asp:Parameter Name="Adresa" Type="String" />
            <asp:Parameter Name="JMBG" Type="String" />
            <asp:Parameter Name="RegBr" />
            <asp:Parameter Name="LicniBroj" Type="String" />
            <asp:Parameter Name="PreduzeceID" Type="Int64" />
            <asp:Parameter Name="Nepoznat" Type="Boolean" />
            <asp:Parameter Name="Umro" Type="Boolean" />
            <asp:Parameter Name="Penzioner" Type="Boolean" />
            <asp:Parameter Name="Reon" />
            <asp:Parameter Name="PravnoLice" />
        </InsertParameters>
        <UpdateParameters>
            <asp:Parameter Name="ZavedenKodPov" Type="String" />
            <asp:Parameter Name="Ime" Type="String" />
            <asp:Parameter Name="Mjesto" Type="String" />
            <asp:Parameter Name="Adresa" Type="String" />
            <asp:Parameter Name="JMBG" Type="String" />
            <asp:Parameter Name="LicniBroj" Type="String" />
            <asp:Parameter Name="PreduzeceID" Type="Int64" />
            <asp:Parameter Name="Nepoznat" Type="Boolean" />
            <asp:Parameter Name="Umro" Type="Boolean" />
            <asp:Parameter Name="Penzioner" Type="Boolean" />
            <asp:Parameter Name="Reon" />
            <asp:Parameter Name="PravnoLice" />
            <asp:Parameter Name="DuznikID" Type="Int64" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
        DataKeyNames="DuznikID" DataSourceID="SqlDataSource1" DefaultMode="Insert" 
        Height="50px" Width="353px">
        <Fields>
            <asp:BoundField DataField="DuznikID" HeaderText="DuznikID" 
                InsertVisible="False" ReadOnly="True" SortExpression="DuznikID" />
            <asp:BoundField DataField="ZavedenKodPov" HeaderText="Zaveden kod pov." 
                SortExpression="ZavedenKodPov" />
            <asp:BoundField DataField="Ime" HeaderText="Ime" SortExpression="Ime" />
            <asp:BoundField DataField="Mjesto" HeaderText="Mjesto" 
                SortExpression="Mjesto" />
            <asp:BoundField DataField="Reon" HeaderText="Reon" SortExpression="Reon" />
            <asp:BoundField DataField="Adresa" HeaderText="Adresa" 
                SortExpression="Adresa" />
            <asp:BoundField DataField="JMBG" HeaderText="JMBG" SortExpression="JMBG" />
            <asp:BoundField DataField="RegBr" HeaderText="Reg br." SortExpression="RegBr" />
            <asp:BoundField DataField="LicniBroj" HeaderText="Lični broj" 
                SortExpression="LicniBroj" />
            <asp:TemplateField HeaderText="Zaposlen kod" SortExpression="PreduzeceID">
                <EditItemTemplate>
                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("PreduzeceID") %>'></asp:TextBox>
                </EditItemTemplate>
                <InsertItemTemplate>
                    <asp:DropDownList ID="DropDownList1" runat="server" 
                        DataSourceID="SqlDataSource2" DataTextField="Naziv" 
                        DataValueField="PreduzeceID" SelectedValue='<%# Bind("PreduzeceID") %>'>
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                        SelectCommand="SELECT [PreduzeceID], [Naziv] FROM [Preduzece]">
                    </asp:SqlDataSource>
                </InsertItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("PreduzeceNaziv") %>'></asp:Label>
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
                InsertText="Dodaj" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                ShowInsertButton="True" UpdateText="Potvrdi" />
        </Fields>
    </asp:DetailsView>
<br />
</asp:Content>
