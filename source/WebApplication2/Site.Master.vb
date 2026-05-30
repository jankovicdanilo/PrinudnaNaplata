Public Class Site
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Not Roles.IsUserInRole("Administratori") And Not Roles.IsUserInRole("Korisnici")) Then
            NavigationMenu.Items.RemoveAt(7)
            NavigationMenu.Items.RemoveAt(6)
            NavigationMenu.Items.RemoveAt(5)
            NavigationMenu.Items.RemoveAt(4)
            NavigationMenu.Items.RemoveAt(3)
            NavigationMenu.Items.RemoveAt(2)
            NavigationMenu.Items.RemoveAt(1)
            DropDownList1.Visible = False
        ElseIf (Roles.IsUserInRole("Korisnici")) Then
            'NavigationMenu.Items.RemoveAt(7)
            NavigationMenu.Items.RemoveAt(5)
            NavigationMenu.Items.RemoveAt(3)
            NavigationMenu.Items.RemoveAt(2)
        End If

        If IsNothing(Session.Item("UserName")) Then
            Session.Add("UserName", Page.User.Identity.Name)
        End If

        Session.Item("UserName") = Page.User.Identity.Name

        Dim DefaultKlijent As Integer

        Dim dv As DataView
        dv = CType(SqlDataSource2.Select(DataSourceSelectArguments.Empty), DataView)

        If IsNothing(dv) Then
            DefaultKlijent = -1
        Else
            If dv.Count = 0 Then
                DefaultKlijent = -1
            Else
                DefaultKlijent = CType(dv.Table.Rows(0)(0), Integer)
            End If
        End If

        If IsNothing(Session.Item("KlijentID")) Or Not IsNumeric(Session.Item("KlijentID")) Then
            Session.Add("KlijentID", CStr(DefaultKlijent))
        End If
        'MsgBox("SAD!" + Session.Item("KlijentID").ToString)
        If IsPostBack Then
            Session.Item("KlijentID") = DropDownList1.SelectedValue
        Else
            If DefaultKlijent <> -1 Then
                DropDownList1.SelectedValue = Session.Item("KlijentID").ToString
            End If
        End If

        dv = CType(SqlDataSource3.Select(DataSourceSelectArguments.Empty), DataView)

        Dim DozvoliIzmjene As Integer
        DozvoliIzmjene = 0

        If IsNothing(dv) Then
            DozvoliIzmjene = 0
        Else
            If dv.Count = 0 Then
                DozvoliIzmjene = 0
            Else
                DozvoliIzmjene = CType(dv.Table.Rows(0)(0), Integer)
            End If
        End If

        If IsNothing(Session.Item("DozvoliIzmjene")) Then
            Session.Add("DozvoliIzmjene", 0)
        End If

        Session.Item("DozvoliIzmjene") = DozvoliIzmjene


    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles DropDownList1.SelectedIndexChanged
    End Sub

    Protected Sub HeadLoginView_ViewChanged(ByVal sender As Object, ByVal e As EventArgs) Handles HeadLoginView.ViewChanged

    End Sub
End Class