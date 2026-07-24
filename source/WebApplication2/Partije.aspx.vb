Imports System.Data.SqlClient
Imports System.Data.Common
Imports ClosedXML.Excel
Imports System.IO


Public Class Partije
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session.Item("DozvoliIzmjene") = 0 Then
            GridView1.Columns(7).Visible = False

        End If
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        GridView1.DataBind()
        'If GridView1.Rows.Count = 1 Then
        '    Dim JednaPartijaID As Long
        '    Dim dv As DataView
        '    dv = SqlDataSource4.Select(DataSourceSelectArguments.Empty)
        '    JednaPartijaID = CLng(dv.Table.Rows(0)("PartijaID"))
        '    Context.Response.Write("<script> language='javascript'>window.open('Partija.aspx?ID=" & JednaPartijaID & "','_newtab');</script>")

        'End If
    End Sub

    Protected Sub SqlDataSource4_Selecting(sender As Object, e As SqlDataSourceSelectingEventArgs) Handles SqlDataSource4.Selecting

    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim wb As XLWorkbook
        Dim dt As DataTable
        Dim view As DataView
        Dim ms As MemoryStream
        view = SqlDataSource4.Select(DataSourceSelectArguments.Empty)
        dt = view.ToTable()
        Dim dtc As DataTable
        dtc = dt.Clone()
        Dim tccolumn As DataColumn
        For Each tccolumn In dtc.Columns
            If (tccolumn.DataType = System.Type.GetType("System.Boolean")) Then
                tccolumn.DataType = System.Type.GetType("System.String")
            End If
        Next

        Dim trow As DataRow
        Dim tcolumn As DataColumn
        For Each trow In dt.Rows
            dtc.ImportRow(trow)
            Dim newrow As DataRow
            newrow = dtc.Rows.Item(dtc.Rows.Count - 1)
            Dim i As Integer
            For i = 0 To dt.Columns.Count - 1
                If dt.Columns.Item(i).DataType = System.Type.GetType("System.Boolean") Then
                    If (newrow.Item(i).ToString().ToLower() = "true") Then
                        newrow.Item(i) = dt.Columns.Item(i).ColumnName.ToUpper()
                    Else
                        newrow.Item(i) = ""
                    End If
                End If
            Next
        Next

        wb = New XLWorkbook()
        wb.Worksheets.Add(dtc)
        wb.RowHeight = 15
        For Each row In wb.Worksheet("DefaultView").Rows
            row.Height = 15
        Next

        ms = New MemoryStream
        wb.SaveAs(ms)
        Dim MyName As String
        MyName = "Eksport" + " " + DateTime.Now.ToString() + ".xlsx"
        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", "attachment; filename=" + myName)
        Response.ContentType = "application/vnd.ms-excel"
        Response.BinaryWrite(ms.ToArray())
        Response.End()
    End Sub
End Class