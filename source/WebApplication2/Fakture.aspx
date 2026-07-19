<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Fakture.aspx.cs" Inherits="WebApplication2.Fakture" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:SqlDataSource ID="SqlDataSource4" runat="server" 
    ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
    
        
        SelectCommand="select * from Faktura where KlijentID = @KlijentID">
    <SelectParameters>
        <asp:SessionParameter DefaultValue="0" Name="KlijentID" 
                SessionField="KlijentID" Type="Int32" />
    </SelectParameters>
</asp:SqlDataSource>
<asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="FakturaID" 
        DataSourceID="SqlDataSource4" PageSize="100">
    <Columns>
        <asp:BoundField DataField="BrojProfakture" 
                HeaderText="Broj profakture" />
        <asp:BoundField DataField="DatumProfakture" HeaderText="Datum profakture" DataFormatString="{0:d}" />
        <asp:BoundField DataField="BrojFakture" HeaderText="Broj fakture" />
        <asp:BoundField DataField="Datum" DataFormatString="{0:d}" HeaderText="Datum fakture" SortExpression="Datum" />
        <asp:HyperLinkField DataNavigateUrlFields="FakturaID" 
            
            DataNavigateUrlFormatString="Fakture.aspx?FakturaID={0}&amp;Vrsta=Profaktura" HeaderText="Download" 
            Text="Profaktura">
            <ItemStyle HorizontalAlign="Center" />
        </asp:HyperLinkField>
        <asp:HyperLinkField DataNavigateUrlFields="FakturaID" 
            DataNavigateUrlFormatString="Fakture.aspx?FakturaID={0}&amp;Vrsta=Faktura" 
            Text="Faktura" />
    </Columns>
</asp:GridView>
<asp:SqlDataSource ID="SqlDataSource5" runat="server" 
    ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
    DataSourceMode="DataReader" SelectCommand="FakturaZaStampu" 
    SelectCommandType="StoredProcedure">
    <SelectParameters>
        <asp:QueryStringParameter DefaultValue="0" Name="FakturaID" 
            QueryStringField="FakturaID" Type="Int32" />
    </SelectParameters>
</asp:SqlDataSource>
<asp:SqlDataSource ID="SqlDataSource6" runat="server" 
    ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
    DataSourceMode="DataReader" SelectCommand="ProfakturaZaStampu" 
    SelectCommandType="StoredProcedure">
    <SelectParameters>
        <asp:QueryStringParameter DefaultValue="0" Name="FakturaID" 
            QueryStringField="FakturaID" Type="Int32" />
    </SelectParameters>
</asp:SqlDataSource>
</asp:Content>
