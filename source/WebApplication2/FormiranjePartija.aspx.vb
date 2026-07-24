Public Class FormiranjePartija
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("KlijentID") = 0 Then
            lbErrorKlijent.Visible = True
            Button1.Enabled = False
        Else
            lbErrorKlijent.Visible = False
            Button1.Enabled = True
        End If

        If Session.Item("DozvoliIzmjene") = 0 Then
            Button1.Enabled = False
        End If
    End Sub

    Protected Sub Button3_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button3.Click
        If MultiView1.ActiveViewIndex = 0 Then
            MultiView1.ActiveViewIndex = -1
        Else
            MultiView1.ActiveViewIndex = 0
        End If

    End Sub

    Protected Sub Button4_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button4.Click
        If MultiView1.ActiveViewIndex = 1 Then
            MultiView1.ActiveViewIndex = -1
        Else
            MultiView1.ActiveViewIndex = 1
        End If
    End Sub

    Protected Sub Calendar1_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Calendar1.SelectionChanged
        DatumOd.Text = Format(Calendar1.SelectedDate, "dd.MM.yyyy")

    End Sub

    Protected Sub Calendar2_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Calendar2.SelectionChanged
        DatumDo.Text = Format(Calendar2.SelectedDate, "dd.MM.yyyy")
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        If Session.Item("DozvoliIzmjene") = 0 Then
            MsgBox("Nemate pravo pristupa za formiranje partija!")
            Exit Sub
        End If

        If IsDate(DatumOd.Text) Then
            DatumOd.Text = Format(CDate(DatumOd.Text), "dd.MM.yyyy")
        Else
            MsgBox("Nepravilno unesen datum u polju 'datum od'!")
            Exit Sub
        End If

        If IsDate(DatumDo.Text) Then
            DatumDo.Text = Format(CDate(DatumDo.Text), "dd.MM.yyyy")
        Else
            MsgBox("Nepravilno unesen datum u polju 'datum do'!")
            Exit Sub
        End If


        If DatumOd.Text = "" Then
            MsgBox("Morate popuniti početni datum!")
            Exit Sub
        End If
        If DropDownList1.SelectedValue = "" Then
            MsgBox("Morate izabrati izvršni organ / sud!")
            Exit Sub
        End If

      
        SqlDataSource9.Insert()

        Response.Redirect("Partije.aspx")


    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        DetailsView1.DataBind()
        GridView1.DataBind()
        If Session("KlijentID") = 0 Then
            lbErrorKlijent.Visible = True
            Button1.Enabled = False
        Else
            lbErrorKlijent.Visible = False
            Button1.Enabled = True
        End If
        If Session.Item("DozvoliIzmjene") = 0 Then
            Button1.Enabled = False
        End If
    End Sub
End Class