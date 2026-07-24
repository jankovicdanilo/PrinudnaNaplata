<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ExcelImport.aspx.cs" Inherits="WebApplication2.ExcelImport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    Upload fajla:<br />
    <asp:FileUpload ID="FileUpload1" runat="server" />
    <br />
    <asp:Button ID="Button1" runat="server" Text="Upload" />
    <br />
    <br />
    Uploadovani fajlovi:<asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
        InsertCommand="DodajFajl" InsertCommandType="StoredProcedure" 
        SelectCommand="SELECT FileID, OriginalIme, DatumUploada, convert(nvarchar, FileID) + '.' + Ekstenzija as ImeNaServeru FROM [Fajlovi] ORDER BY DatumUploada DESC">
        <InsertParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32" />
            <asp:ControlParameter ControlID="FileUpload1" Name="ImeFajla" 
                PropertyName="FileName" Type="String" />
        </InsertParameters>
    </asp:SqlDataSource>
    <br />
    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="FileID" 
        DataSourceID="SqlDataSource1">
        <Columns>
            <asp:BoundField DataField="OriginalIme" HeaderText="Ime fajla" 
                SortExpression="OriginalIme" />
            <asp:BoundField DataField="DatumUploada" HeaderText="Datum uploada" 
                SortExpression="DatumUploada" />
            <asp:HyperLinkField DataNavigateUrlFields="ImeNaServeru,FileID" 
                DataNavigateUrlFormatString="Import.aspx?ID={0}&amp;FileID={1}" 
                Text="Import..." />
        </Columns>
    </asp:GridView>
</asp:Content>
