Public Class Duznici
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session.Item("DozvoliIzmjene") = 0 Then
            'GridView1.Columns(3).Visible = False
            Button1.Enabled = False
            Button1.Visible = False
        End If
    End Sub


    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        Response.Redirect("NoviDuznik.aspx")
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles GridView1.SelectedIndexChanged

    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click

        GridView1.DataBind()


    End Sub

    Protected Sub PravnaFizicka_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles PravnaFizicka.SelectedIndexChanged

    End Sub
End Class