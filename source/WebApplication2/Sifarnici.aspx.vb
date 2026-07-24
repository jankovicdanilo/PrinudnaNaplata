Public Class Sifarnici
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session.Item("DozvoliIzmjene") = 0 Then
            DetailsView1.Rows(2).Visible = False
            GridView1.Columns(2).Visible = False
            GridView2.Columns(3).Visible = False
            GridView3.Columns(2).Visible = False
            GridView4.Columns(3).Visible = False
            Button1.Enabled = False
            Button2.Enabled = False
            Button3.Enabled = False
        End If
        Dim qsv As String
        qsv = Request.QueryString("view")
        If (Not String.IsNullOrEmpty(qsv)) Then
            If (qsv = "sud") Then
                MultiView1.SetActiveView(ViewSud)
            ElseIf (qsv = "kontniplan") Then
                MultiView1.SetActiveView(ViewKontniPlan)
            ElseIf (qsv = "preduzece") Then
                MultiView1.SetActiveView(ViewPreduzece)
            ElseIf (qsv = "advtarifa") Then
                MultiView1.SetActiveView(ViewAdvTarifa)
            ElseIf (qsv = "podrazumijevanakonta") Then
                MultiView1.SetActiveView(ViewPodrazumijevanaKonta)
            End If
        End If
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        Response.Redirect("NoviSud.aspx")
    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        SqlDataSource2.Insert()
        GridView2.PageIndex = GridView2.PageCount
    End Sub

    Protected Sub Button3_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button3.Click
        If (TextBox1.Text <> "") Then
            SqlDataSource4.Insert()
            GridView4.PageIndex = GridView4.PageCount
        Else
            MsgBox("Morate unijeti novi jedinstveni broj konta!")
        End If
    End Sub

    Protected Sub Menu1_MenuItemClick(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs) Handles Menu1.MenuItemClick
        MultiView1.ActiveViewIndex = Menu1.SelectedItem.Value

    End Sub

    Protected Sub TextBox1_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text = "" Then
            Button3.Enabled = False
        Else
            Button3.Enabled = True

        End If
    End Sub
End Class