<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Sifarnici.aspx.cs" Inherits="WebApplication2.Sifarnici" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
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
            <asp:MenuItem Text="Izvršni organi" Value="0"></asp:MenuItem>
<asp:MenuItem Text="Preduzeća" Value="1"></asp:MenuItem>
<asp:MenuItem Text="Podrazumijevana konta" Value="2"></asp:MenuItem>
            <asp:MenuItem Text="Podrazumijevana adv. tarifa" Value="4"></asp:MenuItem>
            <asp:MenuItem Text="Kontni plan" Value="3">
            </asp:MenuItem>
        </Items>
        <StaticHoverStyle BackColor="#284E98" ForeColor="White" />
        <StaticMenuItemStyle BorderStyle="Solid" BorderWidth="1px" 
            HorizontalPadding="5px" VerticalPadding="2px" />
        <StaticSelectedStyle BackColor="#284E98" ForeColor="White" />
    </asp:Menu>
    <br />
<asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
    <asp:View ID="ViewSud" runat="server">
        Izvršni organi:<asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConflictDetection="CompareAllValues" 
            ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
            DeleteCommand="DELETE FROM [Sud] WHERE [SudID] = @original_SudID AND (([Naziv] = @original_Naziv) OR ([Naziv] IS NULL AND @original_Naziv IS NULL)) AND (([Mjesto] = @original_Mjesto) OR ([Mjesto] IS NULL AND @original_Mjesto IS NULL))" 
            InsertCommand="INSERT INTO [Sud] ([Naziv], [KratakNaziv], [Mjesto]) VALUES (@Naziv, @KratakNaziv, @Mjesto)" 
            OldValuesParameterFormatString="original_{0}" 
            SelectCommand="SELECT [SudID], [Naziv], [KratakNaziv], [Mjesto] FROM [Sud]" 
            UpdateCommand="UPDATE [Sud] SET [Naziv] = @Naziv, [Mjesto] = @Mjesto, [KratakNaziv] = @KratakNaziv WHERE [SudID] = @original_SudID AND (([Naziv] = @original_Naziv) OR ([Naziv] IS NULL AND @original_Naziv IS NULL)) AND (([Mjesto] = @original_Mjesto) OR ([Mjesto] IS NULL AND @original_Mjesto IS NULL))">
            <DeleteParameters>
                <asp:Parameter Name="original_SudID" Type="Int64" />
                <asp:Parameter Name="original_KratakNaziv" Type="String" />
                <asp:Parameter Name="original_Naziv" Type="String" />
                <asp:Parameter Name="original_Mjesto" Type="String" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Naziv" Type="String" />
                <asp:Parameter Name="KratakNaziv" Type="String" />
                <asp:Parameter Name="Mjesto" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="Naziv" Type="String" />
                <asp:Parameter Name="KratakNaziv" Type="String" />
                <asp:Parameter Name="Mjesto" Type="String" />
                <asp:Parameter Name="original_SudID" Type="Int64" />
                <asp:Parameter Name="original_Naziv" Type="String" />
                <asp:Parameter Name="original_KratakNaziv" Type="String" />
                <asp:Parameter Name="original_Mjesto" Type="String" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
            AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="SudID" 
            DataSourceID="SqlDataSource1" ShowHeaderWhenEmpty="True" PageSize="50" >
            <Columns>
                <asp:BoundField DataField="KratakNaziv" HeaderText="Skraćeni naziv" SortExpression="Naziv" />
                <asp:BoundField DataField="Mjesto" HeaderText="Mjesto" 
                    SortExpression="Mjesto" />
                <asp:BoundField DataField="Naziv" HeaderText="Puni naziv" SortExpression="Naziv" />
                <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                    InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                    ShowEditButton="True" UpdateText="Izmijeni">
                <ItemStyle Width="100px" />
                </asp:CommandField>
                <asp:HyperLinkField DataNavigateUrlFields="SudID" 
                    DataNavigateUrlFormatString="Takse.aspx?SudID={0}" Text="Takse...">
                <ItemStyle Width="100px" />
                </asp:HyperLinkField>
            </Columns>
            <EmptyDataTemplate>
                Nije definisan nijedan sud.
            </EmptyDataTemplate>
        </asp:GridView>
        <asp:Button ID="Button1" runat="server" Text="Novi izvršni organ" OnClick="Button1_Click" />
        <br />
    </asp:View>
    <asp:View ID="ViewPreduzece" runat="server">
        Preduzeća:<asp:SqlDataSource ID="SqlDataSource2" runat="server" 
            ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
            DeleteCommand="DELETE FROM [Preduzece] WHERE [PreduzeceID] = @original_PreduzeceID" 
            InsertCommand="INSERT INTO [Preduzece] ([Naziv], [Mjesto], [Adresa]) VALUES (@Naziv, @Mjesto, @Adresa)" 
            OldValuesParameterFormatString="original_{0}" 
            SelectCommand="SELECT [PreduzeceID], [Naziv], [Mjesto], [Adresa] FROM [Preduzece]" 
            
            UpdateCommand="UPDATE [Preduzece] SET [Naziv] = @Naziv, [Mjesto] = @Mjesto, [Adresa] = @Adresa WHERE [PreduzeceID] = @original_PreduzeceID">
            <DeleteParameters>
                <asp:Parameter Name="original_PreduzeceID" Type="Int64" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Naziv" Type="String" />
                <asp:Parameter Name="Mjesto" Type="String" />
                <asp:Parameter Name="Adresa" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="Naziv" Type="String" />
                <asp:Parameter Name="Mjesto" Type="String" />
                <asp:Parameter Name="Adresa" Type="String" />
                <asp:Parameter Name="original_PreduzeceID" Type="Int64" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" 
            DataKeyNames="PreduzeceID" DataSourceID="SqlDataSource2" Width="569px">
            <Columns>
                <asp:BoundField DataField="Naziv" HeaderText="Naziv" SortExpression="Naziv" />
                <asp:BoundField DataField="Mjesto" HeaderText="Mjesto" 
                    SortExpression="Mjesto" />
                <asp:BoundField DataField="Adresa" HeaderText="Adresa" 
                    SortExpression="Adresa" />
                <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                    InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                    ShowEditButton="True" UpdateText="Potvrdi">
                <ItemStyle Width="100px" />
                </asp:CommandField>
            </Columns>
        </asp:GridView>
        <asp:Button ID="Button2" runat="server" Text="Novo preduzeće" OnClick="Button2_Click" />
        <br />
    </asp:View>
    <asp:View ID="ViewPodrazumijevanaKonta" runat="server">
        Podrazumijevana konta:<br />
        <asp:SqlDataSource ID="SqlDataSource3" runat="server" 
            ConflictDetection="CompareAllValues" 
            ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
            OldValuesParameterFormatString="original_{0}" 
            SelectCommand="SELECT [Opis], [PodrazumijevaniKonto], [VrstaPromjeneID] FROM [VrstaPromjene]" 
            UpdateCommand="UPDATE [VrstaPromjene] SET  [PodrazumijevaniKonto] = @PodrazumijevaniKonto WHERE [VrstaPromjeneID] = @original_VrstaPromjeneID">
            <UpdateParameters>
                <asp:Parameter Name="PodrazumijevaniKonto" Type="String" />
                <asp:Parameter Name="original_VrstaPromjeneID" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" 
            DataKeyNames="VrstaPromjeneID" DataSourceID="SqlDataSource3">
            <Columns>
                <asp:BoundField DataField="Opis" HeaderText="Opis" SortExpression="Opis" />
                <asp:BoundField DataField="PodrazumijevaniKonto" 
                    HeaderText="Podrazumijevani konto" SortExpression="PodrazumijevaniKonto" />
                <asp:CommandField CancelText="Odustani" EditText="Izmijeni" SelectText="Označi" 
                    ShowEditButton="True" UpdateText="Prihvati" />
            </Columns>
        </asp:GridView>
    </asp:View>
    <asp:View ID="ViewKontniPlan" runat="server">
        Kontni plan:<br />
        <asp:SqlDataSource ID="SqlDataSource4" runat="server" 
            ConflictDetection="CompareAllValues" 
            ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
            DeleteCommand="DELETE FROM [KontniPlan] WHERE [KontoBroj] = @original_KontoBroj AND (([Naziv] = @original_Naziv) OR ([Naziv] IS NULL AND @original_Naziv IS NULL)) AND (([TroskovnikID] = @original_TroskovnikID) OR ([TroskovnikID] IS NULL AND @original_TroskovnikID IS NULL))" 
            InsertCommand="INSERT INTO [KontniPlan] ([KontoBroj], [Naziv], [TroskovnikID]) VALUES (@NoviKontoBroj, @Naziv, @TroskovnikID)" 
            OldValuesParameterFormatString="original_{0}" 
            SelectCommand="SELECT KontniPlan.KontoBroj, KontniPlan.Naziv, KontniPlan.TroskovnikID, Troskovnik.Opis FROM KontniPlan LEFT OUTER JOIN Troskovnik ON KontniPlan.TroskovnikID = Troskovnik.TroskovnikID" 
            UpdateCommand="UPDATE [KontniPlan] SET [Naziv] = @Naziv, [TroskovnikID] = @TroskovnikID WHERE [KontoBroj] = @original_KontoBroj AND (([Naziv] = @original_Naziv) OR ([Naziv] IS NULL AND @original_Naziv IS NULL)) AND (([TroskovnikID] = @original_TroskovnikID) OR ([TroskovnikID] IS NULL AND @original_TroskovnikID IS NULL))">
            <DeleteParameters>
                <asp:Parameter Name="original_KontoBroj" Type="String" />
                <asp:Parameter Name="original_Naziv" Type="String" />
                <asp:Parameter Name="original_TroskovnikID" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:ControlParameter ControlID="TextBox1" DefaultValue="0000" 
                    Name="NoviKontoBroj" PropertyName="Text" />
                <asp:Parameter Name="Naziv" Type="String" />
                <asp:Parameter Name="TroskovnikID" Type="Int32" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="Naziv" Type="String" />
                <asp:Parameter Name="TroskovnikID" Type="Int32" />
                <asp:Parameter Name="original_KontoBroj" Type="String" />
                <asp:Parameter Name="original_Naziv" Type="String" />
                <asp:Parameter Name="original_TroskovnikID" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:GridView ID="GridView4" runat="server" AllowPaging="True" 
            AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="KontoBroj" 
            DataSourceID="SqlDataSource4">
            <Columns>
                <asp:BoundField DataField="KontoBroj" HeaderText="Broj konta" ReadOnly="True" 
                    SortExpression="KontoBroj" />
                <asp:BoundField DataField="Naziv" HeaderText="Naziv/Opis" 
                    SortExpression="Naziv" />
                <asp:TemplateField HeaderText="Uključi u troškovnik:" 
                    SortExpression="TroskovnikID">
                    <EditItemTemplate>
                        <asp:DropDownList ID="DropDownList1" runat="server" 
                            DataSourceID="SqlDataSource5" DataTextField="Opis" 
                            DataValueField="TroskovnikID" 
                            SelectedValue='<%# Bind("TroskovnikID", "{0}") %>'>
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="SqlDataSource5" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" SelectCommand="SELECT [TroskovnikID], [Opis] FROM [Troskovnik]
UNION ALL
SELECT NULL, '(ne)'"></asp:SqlDataSource>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Opis") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:CommandField CancelText="Odustani" DeleteText="Briši" EditText="Izmjeni" 
                    InsertText="Ubaci" NewText="Novi" SelectText="Označi" ShowDeleteButton="True" 
                    ShowEditButton="True" UpdateText="Prihvati" />
            </Columns>
        </asp:GridView>
        &nbsp;<asp:TextBox ID="TextBox1" runat="server" Width="75px" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
&nbsp;<asp:Button ID="Button3" runat="server" Text="Novi konto" Enabled="False" OnClick="Button3_Click" />
    </asp:View>
    <asp:View ID="ViewAdvTarifa" runat="server">
        <asp:SqlDataSource ID="SqlDataSource6" runat="server" 
            ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
            SelectCommand="SELECT * FROM PodrazumijevanaAdvokatskaTarifa WHERE KlijentID = @KlijentID" 
            
            UpdateCommand="UPDATE PodrazumijevanaAdvokatskaTarifa  SET PodrazumijevanaAdvokatskaTarifa = @PodrazumijevanaAdvokatskaTarifa, PodrazumijevanaAdvokatskaTarifaProcenat = @PodrazumijevanaAdvokatskaTarifaProcenat WHERE KlijentID = @KlijentID">
            <SelectParameters>
                <asp:SessionParameter DefaultValue="-1" Name="KlijentID" 
                    SessionField="KlijentID" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="PodrazumijevanaAdvokatskaTarifa" />
                <asp:Parameter Name="PodrazumijevanaAdvokatskaTarifaProcenat" />
                <asp:Parameter Name="KlijentID" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
            DataSourceID="SqlDataSource6" Height="49px" Width="314px">
            <Fields>
                <asp:BoundField DataField="PodrazumijevanaAdvokatskaTarifa" 
                    DataFormatString="{0:0.00}" HeaderText="Podrazumijevana adv. tarifa" 
                    SortExpression="PodrazumijevanaAdvokatskaTarifa" />
                <asp:BoundField DataField="PodrazumijevanaAdvokatskaTarifaProcenat" 
                    DataFormatString="{0:0.00}" HeaderText="Podrazumijevana adv. tarifa - %" 
                    SortExpression="PodrazumijevanaAdvokatskaTarifaProcenat" />
                <asp:CommandField CancelText="Odustani" EditText="Izmijeni" 
                    ShowEditButton="True" UpdateText="Prihvati" />
            </Fields>
        </asp:DetailsView>
    </asp:View>
</asp:MultiView>
<br />
    </asp:Content>
