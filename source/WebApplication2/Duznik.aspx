<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Duznik.aspx.cs" Inherits="WebApplication2.Duznik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <asp:Menu ID="Menu1" runat="server" BackColor="#B5C7DE" 
        DynamicHorizontalOffset="2" Font-Names="Verdana" Font-Size="0.8em" 
        ForeColor="#284E98" Orientation="Horizontal" StaticSubMenuIndent="10px" OnMenuItemClick="Menu1_MenuItemClick">
        <DynamicHoverStyle BackColor="#284E98" ForeColor="White" />
        <DynamicMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" />
        <DynamicMenuStyle BackColor="#B5C7DE" />
        <DynamicSelectedStyle BackColor="#507CD1" />
        <Items>
            <asp:MenuItem Text="Osnovni podaci" Value="0"></asp:MenuItem>
<asp:MenuItem Text="Članovi porodice" Value="1"></asp:MenuItem>
            <asp:MenuItem Text="Vozilo i nekretnina" Value="6"></asp:MenuItem>
<asp:MenuItem Text="Partije" Value="2"></asp:MenuItem>
            <asp:MenuItem Text="Kartica dužnik-povjerioc" Value="3">
            </asp:MenuItem>
            <asp:MenuItem Text="Kartica povjerioc-advokat" 
                Value="5"></asp:MenuItem>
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
        <asp:View ID="View1" runat="server">
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM [Duznik] WHERE [DuznikID] = @DuznikID" 
                InsertCommand="INSERT INTO [Duznik] ([ZavedenKodPov], [Ime], [Mjesto], [Adresa], [JMBG], [RegBr] [LicniBroj], [PreduzeceID], [Nepoznat], [Umro], [Penzioner], [Reon]) VALUES (@ZavedenKodPov, @Ime, @Mjesto, @Adresa, @JMBG, @RegBr, @LicniBroj, @PreduzeceID, @Nepoznat, @Umro, @Penzioner, @Reon, @PravnoLice)" 
                SelectCommand="SELECT Duznik.*, Preduzece.Naziv as PreduzeceNaziv FROM [Duznik] LEFT OUTER JOIN Preduzece ON Duznik.PreduzeceID = Preduzece.PreduzeceID WHERE ([DuznikID] = @DuznikID)" 
                
                
                
                UpdateCommand="UPDATE [Duznik] SET [ZavedenKodPov] = @ZavedenKodPov, [Ime] = @Ime, [Mjesto] = @Mjesto, [Adresa] = @Adresa, [JMBG] = @JMBG, [LicniBroj] = @LicniBroj, [PreduzeceID] = @PreduzeceID, [Nepoznat] = @Nepoznat, [Umro] = @Umro, [Penzioner] = @Penzioner, [Reon] = @Reon, PravnoLice = @PravnoLice, RegBr = @RegBr WHERE [DuznikID] = @DuznikID">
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
                <SelectParameters>
                    <asp:QueryStringParameter Name="DuznikID" QueryStringField="ID" Type="Int64" />
                </SelectParameters>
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
                    <asp:Parameter Name="RegBr" />
                    <asp:Parameter Name="DuznikID" Type="Int64" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
                DataKeyNames="DuznikID" DataSourceID="SqlDataSource1" Height="50px" 
                Width="353px" OnModeChanged="DetailsView1_ModeChanged">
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
                                DataSourceID="SqlDataSource7" DataTextField="Naziv" 
                                DataValueField="PreduzeceID" SelectedValue='<%# Bind("PreduzeceID") %>'>
                            </asp:DropDownList>
                            <asp:SqlDataSource ID="SqlDataSource7" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT [PreduzeceID], [Naziv]
 FROM [Preduzece]
UNION ALL
select null, null
 ORDER BY [Naziv]"></asp:SqlDataSource>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("PreduzeceID") %>'></asp:TextBox>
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
                        InsertText="Dodaj" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                        ShowEditButton="True" UpdateText="Potvrdi" />
                </Fields>
            </asp:DetailsView>
        </asp:View>
        <asp:View ID="View2" runat="server">
            Članovi porodice:<br />
            <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM [ClanPorodice] WHERE [ClanPorodiceID] = @ClanPorodiceID" 
                InsertCommand="INSERT INTO ClanPorodice(Ime, JMBG, LicniBroj, PreduzeceID, Nepoznat, Umro, Penzioner, DuznikID) VALUES (@Ime, @JMBG, @LicniBroj, @PreduzeceID, 0, 0, 0, @DuznikID)" 
                SelectCommand="SELECT ClanPorodice.*, Preduzece.Naziv as PreduzeceNaziv FROM [ClanPorodice] left outer join Preduzece ON ClanPorodice.PreduzeceID = Preduzece.PreduzeceID WHERE ([DuznikID] = @DuznikID)" 
                UpdateCommand="UPDATE [ClanPorodice] SET [Ime] = @Ime, [JMBG] = @JMBG, [LicniBroj] = @LicniBroj, [PreduzeceID] = @PreduzeceID, [Nepoznat] = @Nepoznat, [Umro] = @Umro, [Penzioner] = @Penzioner WHERE [ClanPorodiceID] = @ClanPorodiceID">
                <DeleteParameters>
                    <asp:Parameter Name="ClanPorodiceID" Type="Int64" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="Ime" Type="String" />
                    <asp:Parameter Name="JMBG" Type="String" />
                    <asp:Parameter Name="LicniBroj" Type="String" />
                    <asp:Parameter Name="PreduzeceID" Type="Int64" />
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
                    <asp:Parameter Name="ClanPorodiceID" Type="Int64" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="ClanPorodiceID" 
                DataSourceID="SqlDataSource2" Width="782px">
                <Columns>
                    <asp:BoundField DataField="Ime" HeaderText="Ime" SortExpression="Ime" />
                    <asp:BoundField DataField="JMBG" HeaderText="JMBG" SortExpression="JMBG" />
                    <asp:BoundField DataField="LicniBroj" HeaderText="Lični broj" 
                        SortExpression="LicniBroj" />
                    <asp:TemplateField HeaderText="Zaposlen kod" SortExpression="PreduzeceID">
                        <EditItemTemplate>
                            <asp:DropDownList ID="DropDownList2" runat="server" 
                                DataSourceID="SqlDataSource8" DataTextField="Naziv" 
                                DataValueField="PreduzeceID" SelectedValue='<%# Bind("PreduzeceID") %>'>
                            </asp:DropDownList>
                            <asp:SqlDataSource ID="SqlDataSource8" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT PreduzeceID, Naziv
FROM Preduzece
UNION ALL
select null, null
ORDER BY Naziv"></asp:SqlDataSource>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("PreduzeceNaziv") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CheckBoxField DataField="Nepoznat" HeaderText="Nepoznat" 
                        SortExpression="Nepoznat" />
                    <asp:CheckBoxField DataField="Umro" HeaderText="Umro" SortExpression="Umro" />
                    <asp:CheckBoxField DataField="Penzioner" HeaderText="Penzioner" 
                        SortExpression="Penzioner" />
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Dodaj" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                        ShowEditButton="True" UpdateText="Izmijeni" />
                </Columns>
                <EmptyDataTemplate>
                    Ni jedan član porodice nije unesen.
                </EmptyDataTemplate>
            </asp:GridView>
            <asp:Button ID="Button1" runat="server" Text="Dodaj novog člana porodice" OnClick="Button1_Click" />
            <br />
        </asp:View>
        <asp:View ID="View3" runat="server">
            Partije ovog dužnika:<br />
            <asp:SqlDataSource ID="SqlDataSource3" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                
                SelectCommand="SELECT Partija.PartijaID, Partija.DuznikID, Partija.BrojPartije, Sud.Naziv, Partija.ResenjeBroj FROM Partija INNER JOIN Sud ON Partija.SudID = Sud.SudID WHERE Partija.DuznikID = @DuznikID AND KlijentID = @KlijentID">
                <SelectParameters>
                    <asp:QueryStringParameter Name="DuznikID" QueryStringField="ID" />
                    <asp:SessionParameter DefaultValue="-1" Name="KlijentID" 
                        SessionField="KlijentID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView2" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataSourceID="SqlDataSource3" 
                Width="471px">
                <Columns>
                    <asp:BoundField DataField="BrojPartije" HeaderText="Broj partije" 
                        SortExpression="BrojPartije" />
                    <asp:BoundField DataField="ResenjeBroj" HeaderText="Rešenje br." 
                        SortExpression="ResenjeBroj" />
                    <asp:BoundField DataField="Naziv" HeaderText="Sud" SortExpression="Naziv" />
                    <asp:HyperLinkField DataNavigateUrlFields="PartijaID" 
                        DataNavigateUrlFormatString="Partija.aspx?ID={0}" Text="Otvori" />
                </Columns>
                <EmptyDataTemplate>
                    Ovaj dužnik nema otvorenih partija.
                </EmptyDataTemplate>
            </asp:GridView>
            <asp:Button ID="Button2" runat="server" Text="Dodaj novu partiju" OnClick="Button2_Click" />
            <br />
        </asp:View>
        <asp:View ID="View4" runat="server">
            Kartica dužnik - povjerioc:<br />
            <asp:SqlDataSource ID="SqlDataSource4" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM Kartica WHERE PromjenaID = @PromjenaID" SelectCommand="SELECT [PromjenaID], [VrstaPromjeneID], k.[PartijaID], [Datum], [KontoBroj], [NazivKonta], [OpisPromjene], [Dug], [Pot] FROM [Kartica] k 
where k.DuznikID = @DuznikID and VrstaPromjeneID = 1 and KlijentID =convert(int, @KlijentID) ORDER BY Datum, PromjenaID" 
                
                UpdateCommand="UPDATE Kartica SET Datum = @Datum, KontoBroj = @KontoBroj, OpisPromjene = @OpisPromjene, Dug = @Dug, Pot = @Pot WHERE PromjenaID = @PromjenaID" 
                
                
                
                InsertCommand="INSERT INTO Kartica (VrstaPromjeneID, DuznikID, KontoBroj, KlijentID, Dug, Pot) VALUES (1, @DuznikID, dbo.DajPodrazumijevaniKonto(1), @KlijentID, 0, 0)">
                <DeleteParameters>
                    <asp:Parameter Name="PromjenaID" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:QueryStringParameter Name="DuznikID" QueryStringField="id" />
                    <asp:SessionParameter Name="KlijentID" SessionField="KlijentID" />
                </InsertParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="DuznikID" 
                        QueryStringField="id" />
                    <asp:SessionParameter DefaultValue="0" Name="KlijentID" 
                        SessionField="KlijentID" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter Name="Datum" Type="DateTime"  />
                    <asp:Parameter Name="KontoBroj" />
                    <asp:Parameter Name="OpisPromjene" />
                    <asp:Parameter Name="Dug" Type="Decimal"/>
                    <asp:Parameter Name="Pot" Type="Decimal"/>
                    <asp:Parameter Name="PromjenaID" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource10" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT SUM(Dug) AS UkupnoDug, SUM(Pot) AS UkupnoPot, SUM(Dug-Pot) AS UkupnoSuma
FROM Kartica
WHERE Kartica.DuznikID = @ID AND VrstaPromjeneID = 1 AND KlijentID = @KlijentID">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                    <asp:SessionParameter DefaultValue="-1" Name="KlijentID" 
                        SessionField="KlijentID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView3" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="PromjenaID" 
                DataSourceID="SqlDataSource4" Width="706px">
                <Columns>
                    <asp:BoundField DataField="PromjenaID" HeaderText="Rbr." InsertVisible="False" 
                        ReadOnly="True" SortExpression="PromjenaID">
                    <ItemStyle Width="80px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:d}" 
                        HeaderText="Datum" SortExpression="Datum" ApplyFormatInEditMode="True">
                    <ItemStyle Width="120px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="KontoBroj" HeaderText="Konto" 
                        SortExpression="KontoBroj">
                    <ItemStyle Width="80px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="OpisPromjene" HeaderText="Opis promjene" 
                        SortExpression="OpisPromjene">
                    <ItemStyle Width="120px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Dug" HeaderText="Dug" SortExpression="Dug" />
                    <asp:BoundField DataField="Pot" HeaderText="Pot" SortExpression="Pot" />
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                        ShowEditButton="True" UpdateText="Potvrdi">
                    <ItemStyle Width="100px" />
                    </asp:CommandField>
                </Columns>
            </asp:GridView>
            <asp:GridView ID="GridView6" runat="server" AutoGenerateColumns="False" 
                BorderStyle="None" BorderWidth="0px" DataSourceID="SqlDataSource10" 
                GridLines="None">
                <Columns>
                    <asp:TemplateField>
                        <ItemStyle Width="395px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="UkupnoDug" HeaderText="Suma dug" ReadOnly="True" 
                        SortExpression="UkupnoDug">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="UkupnoPot" HeaderText="Suma pot" ReadOnly="True" 
                        SortExpression="UkupnoPot">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="UkupnoSuma" HeaderText="Saldo" ReadOnly="True" 
                        SortExpression="UkupnoSuma">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
            <br />
            <asp:Button ID="Button3" runat="server" Text="Dodaj novu stavku" OnClick="Button3_Click" />
        </asp:View>
        <asp:View ID="View5" runat="server">
            Kartica dužnik - advokat:<br />
            <asp:SqlDataSource ID="SqlDataSource5" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM Kartica WHERE PromjenaID = @PromjenaID" SelectCommand="SELECT [PromjenaID], [VrstaPromjeneID], k.[PartijaID], [Datum], [KontoBroj], [NazivKonta], [OpisPromjene], [Dug], [Pot] FROM [Kartica] k
where k.DuznikID = @DuznikID and VrstaPromjeneID = 2 AND KlijentID = @KlijentID ORDER BY Datum, PromjenaID " 
                
                UpdateCommand="UPDATE Kartica SET Datum = @Datum, KontoBroj = @KontoBroj, OpisPromjene = @OpisPromjene, Dug = @Dug, Pot = @Pot WHERE PromjenaID = @PromjenaID" 
                
                
                InsertCommand="INSERT INTO Kartica (DuznikID, VrstaPromjeneID, KontoBroj) VALUES (@DuznikID, 2, dbo.DajPodrazumijevaniKonto(2))">
                <DeleteParameters>
                    <asp:Parameter Name="PromjenaID" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="DuznikID" />
                </InsertParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="DuznikID" 
                        QueryStringField="id" />
                    <asp:SessionParameter DefaultValue="-1" Name="KlijentID" 
                        SessionField="KlijentID" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter Name="Datum" Type="DateTime" />
                    <asp:Parameter Name="KontoBroj" />
                    <asp:Parameter Name="OpisPromjene" />
                    <asp:Parameter Name="Dug"  Type="Decimal"/>
                    <asp:Parameter Name="Pot"  Type="Decimal"/>
                    <asp:Parameter Name="PromjenaID" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource11" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT SUM(Dug) AS UkupnoDug, SUM(Pot) AS UkupnoPot, SUM(Dug-Pot) AS UkupnoSuma
FROM Kartica 
WHERE Kartica.DuznikID = @ID AND VrstaPromjeneID = 2 AND KlijentID = @KlijentID">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                    <asp:SessionParameter DefaultValue="-1" Name="KlijentID" 
                        SessionField="KlijentID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView7" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="PromjenaID" 
                DataSourceID="SqlDataSource5" Width="706px">
                <Columns>
                    <asp:BoundField DataField="PromjenaID" HeaderText="Rbr." InsertVisible="False" 
                        ReadOnly="True" SortExpression="PromjenaID">
                    <ItemStyle Width="80px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:dd.MM.yyyy} " 
                        HeaderText="Datum" SortExpression="Datum" ApplyFormatInEditMode="True">
                    <ItemStyle Width="120px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="KontoBroj" HeaderText="Konto" 
                        SortExpression="KontoBroj">
                    <ItemStyle Width="80px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="OpisPromjene" HeaderText="Opis promjene" 
                        SortExpression="OpisPromjene">
                    <ItemStyle Width="120px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Dug" SortExpression="Dug">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Dug") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("Dug") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="100px" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pot" SortExpression="Pot">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Pot") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("Pot") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="100px" />
                    </asp:TemplateField>
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                        ShowEditButton="True" UpdateText="Potvrdi">
                    <ItemStyle Width="100px" />
                    </asp:CommandField>
                </Columns>
            </asp:GridView>
            <asp:GridView ID="GridView9" runat="server" AutoGenerateColumns="False" 
                BorderStyle="None" BorderWidth="0px" DataSourceID="SqlDataSource11" 
                GridLines="None">
                <Columns>
                    <asp:TemplateField>
                        <ItemStyle Width="395px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="UkupnoDug" HeaderText="Suma dug" ReadOnly="True" 
                        SortExpression="UkupnoDug">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="UkupnoPot" HeaderText="Suma pot" ReadOnly="True" 
                        SortExpression="UkupnoPot">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="UkupnoSuma" HeaderText="Saldo" ReadOnly="True" 
                        SortExpression="UkupnoSuma">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </asp:View>
        <asp:View ID="View6" runat="server">
            Kartica povjerioc - advokat:<br />
            <asp:SqlDataSource ID="SqlDataSource6" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM Kartica WHERE PromjenaID = @PromjenaID" SelectCommand="SELECT [PromjenaID], [VrstaPromjeneID], k.[PartijaID], [Datum], [KontoBroj], [NazivKonta], [OpisPromjene], [Dug], [Pot] FROM [Kartica] k 
where k.DuznikID = @DuznikID and VrstaPromjeneID = 3 AND KlijentID = @KlijentID ORDER BY Datum, PromjenaID" 
                
                UpdateCommand="UPDATE Kartica SET Datum = @Datum, KontoBroj = @KontoBroj, OpisPromjene = @OpisPromjene, Dug = @Dug, Pot = @Pot WHERE PromjenaID = @PromjenaID" 
                
                
                
                InsertCommand="INSERT INTO Kartica (DuznikID, VrstaPromjeneID, KontoBroj) VALUES (@DuznikID, 3, dbo.DajPodrazumijevaniKonto(3))">
                <DeleteParameters>
                    <asp:Parameter Name="PromjenaID" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="DuznikID" />
                </InsertParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="DuznikID" 
                        QueryStringField="id" />
                    <asp:SessionParameter DefaultValue="-1" Name="KlijentID" 
                        SessionField="KlijentID" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter Name="Datum" Type="DateTime"  />
                    <asp:Parameter Name="KontoBroj" />
                    <asp:Parameter Name="OpisPromjene" />
                    <asp:Parameter Name="Dug" />
                    <asp:Parameter Name="Pot" />
                    <asp:Parameter Name="PromjenaID" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDataSource12" runat="server" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT SUM(Dug) AS UkupnoDug, SUM(Pot) AS UkupnoPot, SUM(Dug-Pot) AS UkupnoSuma
FROM Kartica 
WHERE Kartica.DuznikID = @ID AND VrstaPromjeneID = 3 AND KlijentID = @KlijentID">
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="ID" QueryStringField="ID" />
                    <asp:SessionParameter DefaultValue="-1" Name="KlijentID" 
                        SessionField="KlijentID" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView8" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="PromjenaID" 
                DataSourceID="SqlDataSource6" Width="706px">
                <Columns>
                    <asp:BoundField DataField="PromjenaID" HeaderText="Rbr." InsertVisible="False" 
                        ReadOnly="True" SortExpression="PromjenaID">
                    <ItemStyle Width="80px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Datum" DataFormatString="{0:d} " 
                        HeaderText="Datum" SortExpression="Datum" ApplyFormatInEditMode="True">
                    <ItemStyle Width="120px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="KontoBroj" HeaderText="Konto" 
                        SortExpression="KontoBroj">
                    <ItemStyle Width="80px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="OpisPromjene" HeaderText="Opis promjene" 
                        SortExpression="OpisPromjene">
                    <ItemStyle Width="120px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Dug" SortExpression="Dug">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Dug") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("Dug") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="100px" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Pot" SortExpression="Pot">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Pot") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("Pot") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="100px" />
                    </asp:TemplateField>
                    <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                        InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                        ShowEditButton="True" UpdateText="Potvrdi">
                    <ItemStyle Width="100px" />
                    </asp:CommandField>
                </Columns>
            </asp:GridView>
            <asp:GridView ID="GridView10" runat="server" AutoGenerateColumns="False" 
                BorderStyle="None" BorderWidth="0px" DataSourceID="SqlDataSource12" 
                GridLines="None">
                <Columns>
                    <asp:TemplateField>
                        <ItemStyle Width="395px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="UkupnoDug" HeaderText="Suma dug" ReadOnly="True" 
                        SortExpression="UkupnoDug">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="UkupnoPot" HeaderText="Suma pot" ReadOnly="True" 
                        SortExpression="UkupnoPot">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="UkupnoSuma" HeaderText="Saldo" ReadOnly="True" 
                        SortExpression="UkupnoSuma">
                    <ItemStyle Font-Bold="True" HorizontalAlign="Right" Width="100px" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </asp:View>
        <asp:View ID="View7" runat="server">
            <asp:SqlDataSource ID="SqlDataSource13" runat="server" 
                ConflictDetection="CompareAllValues" 
                ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
                DeleteCommand="DELETE FROM [Duznik] WHERE [DuznikID] = @original_DuznikID" 
                InsertCommand="INSERT INTO [Duznik] ([VoziloProizvodjac], Vozila, [Nekretnina], [NekretninaPrivremenaMjera], [NekretninaSudskaProdajaZakazana], [NekretninaSudskaProdajaRealizovana]) VALUES (@Vozila, @Nekretnina, @NekretninaPrivremenaMjera, @NekretninaSudskaProdajaZakazana, @NekretninaSudskaProdajaRealizovana)" 
                OldValuesParameterFormatString="original_{0}" 
                SelectCommand="SELECT [DuznikID], Vozila, [Nekretnina], [NekretninaPrivremenaMjera], [NekretninaSudskaProdajaZakazana], [NekretninaSudskaProdajaRealizovana] FROM [Duznik] WHERE ([DuznikID] = @DuznikID)" 
                
                UpdateCommand="UPDATE [Duznik] SET Vozila = @Vozila, [Nekretnina] = @Nekretnina, [NekretninaPrivremenaMjera] = @NekretninaPrivremenaMjera, [NekretninaSudskaProdajaZakazana] = @NekretninaSudskaProdajaZakazana, [NekretninaSudskaProdajaRealizovana] = @NekretninaSudskaProdajaRealizovana WHERE [DuznikID] = @original_DuznikID ">
                <DeleteParameters>
                    <asp:Parameter Name="original_DuznikID" Type="Int64" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="Vozila" />
                    <asp:Parameter Name="Nekretnina" Type="String" />
                    <asp:Parameter Name="NekretninaPrivremenaMjera" Type="Boolean" />
                    <asp:Parameter Name="NekretninaSudskaProdajaZakazana" Type="Boolean" />
                    <asp:Parameter Name="NekretninaSudskaProdajaRealizovana" Type="Boolean" />
                </InsertParameters>
                <SelectParameters>
                    <asp:QueryStringParameter DefaultValue="0" Name="DuznikID" 
                        QueryStringField="ID" Type="Int64" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:Parameter Name="Vozila" />
                    <asp:Parameter Name="Nekretnina" Type="String" />
                    <asp:Parameter Name="NekretninaPrivremenaMjera" Type="Boolean" />
                    <asp:Parameter Name="NekretninaSudskaProdajaZakazana" Type="Boolean" />
                    <asp:Parameter Name="NekretninaSudskaProdajaRealizovana" Type="Boolean" />
                    <asp:Parameter Name="original_DuznikID" Type="Int64" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <asp:DetailsView ID="DetailsView2" runat="server" AutoGenerateRows="False" 
                DataKeyNames="DuznikID" DataSourceID="SqlDataSource13" Height="50px" 
                Width="650px" OnModeChanged="DetailsView2_ModeChanged">
                <Fields>
                    <asp:BoundField DataField="Vozila" HeaderText="Vozila" 
                        SortExpression="Vozila" />
                    <asp:BoundField DataField="Nekretnina" HeaderText="Nekretnina" 
                        SortExpression="Nekretnina" >
                    <ControlStyle Height="200px" Width="400px" />
                    </asp:BoundField>
                    <asp:CheckBoxField DataField="NekretninaPrivremenaMjera" 
                        HeaderText="Nekretnina - Privremena mjera" 
                        SortExpression="NekretninaPrivremenaMjera" />
                    <asp:CheckBoxField DataField="NekretninaSudskaProdajaZakazana" 
                        HeaderText="Nekretnina - Sudska prodaja zakazana" 
                        SortExpression="NekretninaSudskaProdajaZakazana" />
                    <asp:CheckBoxField DataField="NekretninaSudskaProdajaRealizovana" 
                        HeaderText="Nekretnina - Sudska prodaja realizovana" 
                        SortExpression="NekretninaSudskaProdajaRealizovana" />
                    <asp:CommandField CancelText="Odustani" EditText="Izmijeni" 
                        ShowEditButton="True" UpdateText="Prihvati" />
                </Fields>
            </asp:DetailsView>
            <br />
        </asp:View>
    </asp:MultiView>
    <br />
    </asp:Content>
