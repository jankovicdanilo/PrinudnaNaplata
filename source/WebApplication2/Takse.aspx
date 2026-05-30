<%@ Page Title="" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Takse.aspx.cs" Inherits="WebApplication2.Takse" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConflictDetection="CompareAllValues" 
        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
        DeleteCommand="DELETE FROM [Taksa] WHERE [TaksaID] = @original_TaksaID" 
        InsertCommand="INSERT INTO [Taksa] ([SudID], [Od], [Do], [TaksaIznos], [Procenat]) VALUES (@sudID, @Od, @Do, @TaksaIznos, @Procenat) " 
        OldValuesParameterFormatString="original_{0}" 
        SelectCommand="SELECT [TaksaID], [SudID], [Od], [Do], [TaksaIznos], [Procenat] FROM [Taksa] WHERE @sudID = SudID" 
        
        UpdateCommand="UPDATE [Taksa] SET [Od] = @Od, [Do] = @Do, [TaksaIznos] = @TaksaIznos, [Procenat] = @Procenat WHERE [TaksaID] = @original_TaksaID">
        <DeleteParameters>
            <asp:Parameter Name="original_TaksaID" Type="Int64" />
        </DeleteParameters>
        <InsertParameters>
            <asp:QueryStringParameter DefaultValue="" Name="SudID" QueryStringField="SudID" 
                Type="Int64" />
            <asp:Parameter DefaultValue="0" Name="Od" Type="Decimal" />
            <asp:Parameter DefaultValue="0" Name="Do" Type="Decimal" />
            <asp:Parameter DefaultValue="" Name="TaksaIznos" Type="Decimal" />
            <asp:Parameter Name="Procenat" Type="Decimal" />
        </InsertParameters>
        <SelectParameters>
            <asp:QueryStringParameter DefaultValue="0" Name="sudID" 
                QueryStringField="SudID" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="Od" Type="Decimal" />
            <asp:Parameter Name="Do" Type="Decimal" />
            <asp:Parameter Name="TaksaIznos" Type="Decimal" />
            <asp:Parameter Name="Procenat" Type="Decimal" />
            <asp:Parameter Name="original_TaksaID" Type="Int64" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="TaksaID" 
        DataSourceID="SqlDataSource1" Width="569px">
        <Columns>
            <asp:BoundField DataField="Od" HeaderText="Od" SortExpression="Od" />
            <asp:BoundField DataField="Do" HeaderText="Do" SortExpression="Do" />
            <asp:BoundField DataField="TaksaIznos" HeaderText="Iznos takse (aps.)" 
                SortExpression="TaksaIznos" />
            <asp:BoundField DataField="Procenat" HeaderText="Iznos takse (procent.)" 
                SortExpression="Procenat" />
            <asp:CommandField CancelText="Odustani" DeleteText="Obriši" EditText="Izmijeni" 
                InsertText="Dodaj" NewText="Nova" SelectText="Označi" ShowDeleteButton="True" 
                ShowEditButton="True" UpdateText="Potvrdi" />
        </Columns>
    </asp:GridView>
    <asp:Button ID="Button1" runat="server" Text="Nova taksa..." />
</asp:Content>
