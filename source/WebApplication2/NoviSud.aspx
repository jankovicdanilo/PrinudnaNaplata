<%@ Page Title="Novi sud" Language="C#" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NoviSud.aspx.cs" Inherits="WebApplication2.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConflictDetection="CompareAllValues" 
        ConnectionString="<%$ ConnectionStrings:partijeConnectionStringDuznici %>" 
        DeleteCommand="DELETE FROM [Sud] WHERE [SudID] = @original_SudID AND (([Naziv] = @original_Naziv) OR ([Naziv] IS NULL AND @original_Naziv IS NULL)) AND (([Mjesto] = @original_Mjesto) OR ([Mjesto] IS NULL AND @original_Mjesto IS NULL))" 
        InsertCommand="INSERT INTO [Sud] ([Naziv], [KratakNaziv], [Mjesto]) VALUES (@Naziv, @KratakNaziv, @Mjesto)" 
        OldValuesParameterFormatString="original_{0}" 
        SelectCommand="SELECT [SudID], [Naziv], [KratakNaziv], [Mjesto] FROM [Sud]" 
        UpdateCommand="UPDATE [Sud] SET [Naziv] = @Naziv, [KratakNaziv] = @KratakNaziv, [Mjesto] = @Mjesto WHERE [SudID] = @original_SudID AND (([Naziv] = @original_Naziv) OR ([Naziv] IS NULL AND @original_Naziv IS NULL)) AND (([Mjesto] = @original_Mjesto) OR ([Mjesto] IS NULL AND @original_Mjesto IS NULL))">
        <DeleteParameters>
            <asp:Parameter Name="original_SudID" Type="Int64" />
            <asp:Parameter Name="original_Naziv" Type="String" />
            <asp:Parameter Name="original_KratakNaziv" Type="String" />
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
    <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
        DataKeyNames="SudID" DataSourceID="SqlDataSource1" DefaultMode="Insert" 
        Height="50px"  >
        <Fields>
            <asp:BoundField DataField="KratakNaziv" HeaderText="Skraćeni naziv" SortExpression="Naziv" ControlStyle-Width="500px" />
            <asp:BoundField DataField="Mjesto" HeaderText="Mjesto"  ControlStyle-Width="500px"
                SortExpression="Mjesto" />
            <asp:BoundField DataField="Naziv" HeaderText="Puni naziv" SortExpression="Naziv" ControlStyle-Width="500px" />

            <asp:CommandField CancelText="Poništi" DeleteText="Obriši" EditText="Izmijeni" 
                InsertText="Dodaj" NewText="Novi" SelectText="Označi" ShowInsertButton="True" 
                UpdateText="Dodaj" />
        </Fields>
    </asp:DetailsView>
</asp:Content>
