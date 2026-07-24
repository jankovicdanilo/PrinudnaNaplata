Public Class Duznik
    Inherits System.Web.UI.Page




    Private Sub DetailsView1_ItemDeleted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DetailsViewDeletedEventArgs) Handles DetailsView1.ItemDeleted
        Response.Redirect("Duznici.aspx")
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        'Response.Redirect("NoviClanPorodice.aspx?ID=" & Request.QueryString("ID"))
        SqlDataSource2.Insert()
    End Sub

    Protected Sub DetailsView1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DetailsViewPageEventArgs) Handles DetailsView1.PageIndexChanging

    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        Response.Redirect("NovaPartija.aspx?DuznikID=" & Request.QueryString("ID"))
    End Sub

    Protected Sub Menu1_MenuItemClick(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs) Handles Menu1.MenuItemClick
        MultiView1.ActiveViewIndex = Menu1.SelectedItem.Value
    End Sub


    Protected Sub Button3_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button3.Click
        SqlDataSource4.Insert()
    End Sub


    Private Sub Duznik_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session.Item("DozvoliIzmjene") = 0 Then
            DetailsView1.ChangeMode(DetailsViewMode.ReadOnly)
            DetailsView1.Rows(14).Visible = False
            DetailsView2.Rows(5).Visible = False

            GridView1.Columns(7).Visible = False
            GridView3.Columns(6).Visible = False
            GridView7.Columns(6).Visible = False
            GridView8.Columns(6).Visible = False
            'DetailsView2.Rows(10).Visible = False
            Button1.Enabled = False
            Button2.Enabled = False
            Button3.Enabled = False
        End If
    End Sub
    Private Sub ObradiGreske(ByRef sender As Object, ByRef e As EventArgs)
        Dim msg As String = "Message from server side"
        If TypeOf e Is System.Web.UI.WebControls.DetailsViewUpdatedEventArgs Then
            Dim ve As System.Web.UI.WebControls.DetailsViewUpdatedEventArgs
            ve = CType(e, System.Web.UI.WebControls.DetailsViewUpdatedEventArgs)
            If Not IsNothing(ve.Exception) Then
                If ve.Exception.Message.Contains("was not recognized as a valid DateTime") Then
                    msg = "Unijeli ste datum nepravilnog formata. " & vbNewLine & "Datum mora biti formata dd.mm.gggg ili gggg-mm-dd" & vbNewLine & "Ispravite unesene podatke, ili odustanite od izmjene."
                ElseIf ve.Exception.Message.Contains("was not in a correct format.") Then
                    msg = "Unijeli ste podatak nepravilnog formata. " & vbNewLine & "Ispravite unesene podatke, ili odustanite od izmjene."
                Else
                    msg = "Došlo je do greške prilikom ažuriranja podataka." & vbNewLine & ve.Exception.Message & vbNewLine & "Ispravite unesene podatke, ili odustanite od izmjene."
                End If

                lblError.Text = msg
                lblError.Visible = True

                ve.KeepInEditMode = True
                ve.ExceptionHandled = True
            Else
                lblError.Text = ""
                lblError.Visible = False
            End If
        ElseIf TypeOf e Is System.Web.UI.WebControls.GridViewUpdatedEventArgs Then
            Dim ve As System.Web.UI.WebControls.GridViewUpdatedEventArgs
            ve = CType(e, System.Web.UI.WebControls.GridViewUpdatedEventArgs)
            If Not IsNothing(ve.Exception) Then
                If ve.Exception.Message.Contains("was not recognized as a valid DateTime") Then
                    msg = "Unijeli ste datum nepravilnog formata. " & vbNewLine & "Datum mora biti formata dd.mm.gggg ili gggg-mm-dd" & vbNewLine & "Ispravite unesene podatke, ili odustanite od izmjene."
                ElseIf ve.Exception.Message.Contains("was not in a correct format.") Then
                    msg = "Unijeli ste podatak nepravilnog formata. " & vbNewLine & "Ispravite unesene podatke, ili odustanite od izmjene."
                Else
                    msg = "Došlo je do greške prilikom ažuriranja podataka." & vbNewLine & ve.Exception.Message & vbNewLine & "Ispravite unesene podatke, ili odustanite od izmjene."
                End If

                lblError.Text = msg
                lblError.Visible = True

                ve.KeepInEditMode = True
                ve.ExceptionHandled = True
            Else
                lblError.Text = ""
                lblError.Visible = False
            End If
        Else
            lblError.Text = ""
            lblError.Visible = False
            Exit Sub
        End If
    End Sub
    Protected Sub DetailsView1_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DetailsViewUpdatedEventArgs) Handles DetailsView1.ItemUpdated
        ObradiGreske(sender, e)
    End Sub

    Protected Sub DetailsView1_ModeChanged(ByVal sender As Object, ByVal e As EventArgs) Handles DetailsView1.ModeChanged
        ObradiGreske(sender, e)
    End Sub

    Private Sub GridView1_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView1.RowCancelingEdit
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView1_RowUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdatedEventArgs) Handles GridView1.RowUpdated
        ObradiGreske(sender, e)
    End Sub

    Private Sub GridView3_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView3.RowCancelingEdit
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView3_RowUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdatedEventArgs) Handles GridView3.RowUpdated
        ObradiGreske(sender, e)
    End Sub

    Private Sub GridView8_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView8.RowCancelingEdit
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView8_RowUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdatedEventArgs) Handles GridView8.RowUpdated
        ObradiGreske(sender, e)
    End Sub

    Protected Sub DetailsView2_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DetailsViewUpdatedEventArgs) Handles DetailsView2.ItemUpdated
        ObradiGreske(sender, e)
    End Sub

    Private Sub DetailsView2_ModeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DetailsView2.ModeChanged
        ObradiGreske(sender, e)
    End Sub
End Class