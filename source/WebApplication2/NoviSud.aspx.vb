Public Class WebForm1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub DetailsView1_ModeChanged(sender As Object, e As EventArgs) Handles DetailsView1.ModeChanged
        If (Not String.IsNullOrEmpty(Request.QueryString("PartijaID"))) Then
            Response.Redirect("Partija.aspx?ID=" & Request.QueryString("PartijaID") & "&view=edit")
        End If
    End Sub
End Class