Public Class ExcelImport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session.Item("DozvoliIzmjene") = 0 Then
            Button1.Enabled = False
            GridView1.Columns(2).Visible = False
        End If
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        If FileUpload1.HasFile() Then
            If Right(FileUpload1.FileName, 4) = ".xls" Or Right(FileUpload1.FileName, 5) = ".xlsx" Then
                SqlDataSource1.Insert()
                GridView1.DataBind()
            Else
                MsgBox("Validna ekstenzija excel fajla je .xls ili .xlsx! ")
                Exit Sub
            End If
        Else
            MsgBox("Niste izabrali fajl!")
            Exit Sub
        End If
    End Sub

    Protected Sub SqlDataSource1_Inserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.SqlDataSourceStatusEventArgs) Handles SqlDataSource1.Inserted
        Dim command As System.Data.Common.DbCommand = e.Command
        Dim id As String
        Dim ext As String
        ext = System.IO.Path.GetExtension(FileUpload1.FileName)
        id = command.Parameters("@RETURN_VALUE").Value
        FileUpload1.SaveAs(Server.MapPath("~\fajlovi\" + id + ext))
    End Sub
End Class