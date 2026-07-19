Imports System.Data
Imports System.Data.OleDb
Public Class Import
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("KlijentID") = 0 Or IsNothing(Session("KlijentID")) Then
            Label1.Text = "Za excel import neophodno je odabrati klijenta!"
            'Response.Redirect("ExcelImport.aspx")
            Exit Sub
            'Response.Redirect("ExcelImport.aspx")
            Exit Sub
        End If


        Dim fajl As String

        fajl = MapPath("fajlovi/" + Request.QueryString("ID"))

        If Not System.IO.File.Exists(fajl) Then
            Label1.Text = "Izabrani fajl ne postoji!"
            Exit Sub
        End If

        If Not IsNumeric(Request.QueryString("FileID")) Then
            Label1.Text = "Greška u zahtjevnom kodu!"
            Exit Sub
        End If

        If Not Request.QueryString("FileID") = Left(Request.QueryString("ID"), Len(Request.QueryString("FileID"))) Then
            Label1.Text = "Greška u zahtjevnom kodu!"
            Exit Sub
        End If

        Dim sConnectionStringExcel As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & fajl & ";Excel 12.0 Xml;HDR=YES"
        Dim objConnExcel As New OleDbConnection(sConnectionStringExcel)
        objConnExcel.Open()
        Dim objCmdSelectExcel As New OleDbCommand("SELECT ZavedenKodPov, Ime, Mjesto, Adresa, JMBG, RegBr, LicniBroj, ZaposlenKod, Nepoznat, Umro, Penzioner, Reon, VoziloProizvodjac, VoziloModel, VoziloRegistracija, Nekretnina, Datum, KontoBroj, NazivKonta, OpisPromjene, Dug, Pot FROM [Sheet1$]", objConnExcel)
        Dim objAdapterExcel As New OleDbDataAdapter()
        objAdapterExcel.SelectCommand = objCmdSelectExcel
        Dim objDatasetExcel As New DataSet()
        Try
            objAdapterExcel.Fill(objDatasetExcel, "XLData")
        Catch ex As Exception
            Label1.Text = "Nepravilan format excel fajla! " + ex.Message
            'Response.Redirect("ExcelImport.aspx")
            Exit Sub

        End Try

        Dim tExcel As DataTable
        tExcel = objDatasetExcel.Tables(0)

        Dim sConnectionStringDB As String = ""
        Dim rootWebConfig As System.Configuration.Configuration
        rootWebConfig = System.Web.Configuration.WebConfigurationManager.OpenWebConfiguration("/PrinudnaNaplata")
        Dim connString As System.Configuration.ConnectionStringSettings
        If (rootWebConfig.ConnectionStrings.ConnectionStrings.Count > 0) Then
            'MsgBox(rootWebConfig.ConnectionStrings.ConnectionStrings(1).ConnectionString)
            connString = rootWebConfig.ConnectionStrings.ConnectionStrings("partijeConnectionStringDuznici")
            'MsgBox(connString)
            If Not (IsNothing(connString.ConnectionString)) Then
                sConnectionStringDB = "Provider=SQLOLEDB;" + connString.ConnectionString
            Else
                sConnectionStringDB = ""
            End If
        End If


        Dim objConnDB As New OleDbConnection(sConnectionStringDB)
        objConnDB.Open()



        Dim objCmdSelectDBDuznik As New OleDbCommand("SELECT ZavedenKodPov, Ime, Mjesto, Adresa, JMBG, RegBr, LicniBroj, ZaposlenKod, Nepoznat, Umro, Penzioner, Reon, VoziloProizvodjac, VoziloModel, VoziloRegistracija, Nekretnina FROM tmpImportDuznik")
        Dim objCmdInsertDBDuznik As New OleDbCommand("INSERT INTO tmpImportDuznik (ZavedenKodPov, Ime, Mjesto, Adresa, JMBG, RegBr, LicniBroj, ZaposlenKod, Nepoznat, Umro, Penzioner, Reon, VoziloProizvodjac, VoziloModel, VoziloRegistracija, Nekretnina) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)")
        Dim objCmdDeleteDBDuznik As New OleDbCommand("DELETE FROM tmpImportDuznik")
        Dim objAdapterDBDuznik As New OleDbDataAdapter()
        objAdapterDBDuznik.InsertCommand = objCmdInsertDBDuznik
        objAdapterDBDuznik.SelectCommand = objCmdSelectDBDuznik
        objAdapterDBDuznik.DeleteCommand = objCmdDeleteDBDuznik
        objAdapterDBDuznik.InsertCommand.Connection = objConnDB
        objAdapterDBDuznik.SelectCommand.Connection = objConnDB
        objAdapterDBDuznik.DeleteCommand.Connection = objConnDB
        objCmdDeleteDBDuznik.ExecuteNonQuery()
        objAdapterDBDuznik.InsertCommand.Parameters.Add("ZavedenKodPov", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("ZavedenKodPov").SourceColumn = "ZavedenKodPov"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("Ime", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("Ime").SourceColumn = "Ime"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("Mjesto", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("Mjesto").SourceColumn = "Mjesto"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("Adresa", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("Adresa").SourceColumn = "Adresa"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("JMBG", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("JMBG").SourceColumn = "JMBG"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("RegBr", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("RegBr").SourceColumn = "RegBr"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("LicniBroj", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("LicniBroj").SourceColumn = "LicniBroj"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("ZaposlenKod", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("ZaposlenKod").SourceColumn = "ZaposlenKod"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("Nepoznat", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("Nepoznat").SourceColumn = "Nepoznat"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("Umro", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("Umro").SourceColumn = "Umro"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("Penzioner", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("Penzioner").SourceColumn = "Penzioner"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("Reon", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("Reon").SourceColumn = "Reon"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("VoziloProizvodjac", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("VoziloProizvodjac").SourceColumn = "VoziloProizvodjac"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("VoziloModel", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("VoziloModel").SourceColumn = "VoziloModel"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("VoziloRegistracija", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("VoziloRegistracija").SourceColumn = "VoziloRegistracija"
        objAdapterDBDuznik.InsertCommand.Parameters.Add("Nekretnina", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBDuznik.InsertCommand.Parameters("Nekretnina").SourceColumn = "Nekretnina"
        Dim objDatasetDBDuznik As New DataSet()
        objAdapterDBDuznik.Fill(objDatasetDBDuznik, "tmpImportDuznik")
        Dim tDBDuznik As DataTable
        tDBDuznik = objDatasetDBDuznik.Tables(0)
        Dim nRowDuznik As Data.DataRow

        Dim objCmdSelectDBKartica As New OleDbCommand("SELECT ZavedenKodPov, Datum, KontoBroj, NazivKonta, OpisPromjene, Dug, Pot FROM tmpImportKartica")
        Dim objCmdInsertDBKartica As New OleDbCommand("INSERT INTO tmpImportKartica (ZavedenKodPov, Datum, KontoBroj, NazivKonta, OpisPromjene, Dug, Pot) VALUES (?, ?, ?, ?, ?, ?, ?)")
        Dim objCmdDeleteDBKartica As New OleDbCommand("DELETE FROM tmpImportKartica")
        Dim objAdapterDBKartica As New OleDbDataAdapter()
        objAdapterDBKartica.InsertCommand = objCmdInsertDBKartica
        objAdapterDBKartica.SelectCommand = objCmdSelectDBKartica
        objAdapterDBKartica.DeleteCommand = objCmdDeleteDBKartica
        objAdapterDBKartica.InsertCommand.Connection = objConnDB
        objAdapterDBKartica.SelectCommand.Connection = objConnDB
        objAdapterDBKartica.DeleteCommand.Connection = objConnDB
        objCmdDeleteDBKartica.ExecuteNonQuery()
        objAdapterDBKartica.InsertCommand.Parameters.Add("ZavedenKodPov", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBKartica.InsertCommand.Parameters("ZavedenKodPov").SourceColumn = "ZavedenKodPov"
        objAdapterDBKartica.InsertCommand.Parameters.Add("Datum", Data.OleDb.OleDbType.Date)
        objAdapterDBKartica.InsertCommand.Parameters("Datum").SourceColumn = "Datum"
        objAdapterDBKartica.InsertCommand.Parameters.Add("KontoBroj", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBKartica.InsertCommand.Parameters("KontoBroj").SourceColumn = "KontoBroj"
        objAdapterDBKartica.InsertCommand.Parameters.Add("NazivKonta", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBKartica.InsertCommand.Parameters("NazivKonta").SourceColumn = "NazivKonta"
        objAdapterDBKartica.InsertCommand.Parameters.Add("OpisPromjene", Data.OleDb.OleDbType.VarWChar)
        objAdapterDBKartica.InsertCommand.Parameters("OpisPromjene").SourceColumn = "OpisPromjene"
        objAdapterDBKartica.InsertCommand.Parameters.Add("Dug", Data.OleDb.OleDbType.Decimal)
        objAdapterDBKartica.InsertCommand.Parameters("Dug").SourceColumn = "Dug"
        objAdapterDBKartica.InsertCommand.Parameters.Add("Pot", Data.OleDb.OleDbType.Decimal)
        objAdapterDBKartica.InsertCommand.Parameters("Pot").SourceColumn = "Pot"
        Dim objDatasetDBKartica As New DataSet()
        objAdapterDBKartica.Fill(objDatasetDBKartica, "tmpImportKartica")
        Dim tDBKartica As DataTable
        tDBKartica = objDatasetDBKartica.Tables(0)
        Dim nRowKartica As Data.DataRow






        Dim i As Integer

        For i = 0 To tExcel.Rows.Count - 1
            nRowDuznik = tDBDuznik.NewRow()
            nRowDuznik.Item("ZavedenKodPov") = tExcel.Rows(i).Item("ZavedenKodPov")
            nRowDuznik.Item("Ime") = tExcel.Rows(i).Item("Ime")
            nRowDuznik.Item("Mjesto") = tExcel.Rows(i).Item("Mjesto")
            nRowDuznik.Item("Adresa") = tExcel.Rows(i).Item("Adresa")
            nRowDuznik.Item("JMBG") = tExcel.Rows(i).Item("JMBG")
            nRowDuznik.Item("RegBr") = tExcel.Rows(i).Item("RegBr")
            nRowDuznik.Item("LicniBroj") = tExcel.Rows(i).Item("LicniBroj")
            nRowDuznik.Item("ZaposlenKod") = tExcel.Rows(i).Item("ZaposlenKod")
            nRowDuznik.Item("Nepoznat") = tExcel.Rows(i).Item("Nepoznat")
            nRowDuznik.Item("Umro") = tExcel.Rows(i).Item("Umro")
            nRowDuznik.Item("Penzioner") = tExcel.Rows(i).Item("Penzioner")
            nRowDuznik.Item("Reon") = tExcel.Rows(i).Item("Reon")
            nRowDuznik.Item("VoziloProizvodjac") = tExcel.Rows(i).Item("VoziloProizvodjac")
            nRowDuznik.Item("VoziloModel") = tExcel.Rows(i).Item("VoziloModel")
            nRowDuznik.Item("VoziloRegistracija") = tExcel.Rows(i).Item("VoziloRegistracija")
            nRowDuznik.Item("Nekretnina") = tExcel.Rows(i).Item("Nekretnina")
            tDBDuznik.Rows.Add(nRowDuznik)

            If Not (IsDBNull(tExcel.Rows(i).Item("ZavedenKodPov"))) Then
                nRowKartica = tDBKartica.NewRow()
                nRowKartica.Item("ZavedenKodPov") = tExcel.Rows(i).Item("ZavedenKodPov")
                nRowKartica.Item("Datum") = tExcel.Rows(i).Item("Datum")
                nRowKartica.Item("KontoBroj") = tExcel.Rows(i).Item("KontoBroj")
                nRowKartica.Item("NazivKonta") = tExcel.Rows(i).Item("NazivKonta")
                nRowKartica.Item("OpisPromjene") = tExcel.Rows(i).Item("OpisPromjene")
                nRowKartica.Item("Dug") = tExcel.Rows(i).Item("Dug")
                nRowKartica.Item("Pot") = tExcel.Rows(i).Item("Pot")
                tDBKartica.Rows.Add(nRowKartica)
            End If

        Next
        objAdapterDBDuznik.Update(objDatasetDBDuznik.Tables(0))
        objAdapterDBKartica.Update(objDatasetDBKartica.Tables(0))



        Dim objCmdImport As New OleDbCommand("EXEC dbo.ExcelImport ?")
        objCmdImport.Parameters.Add("KlijentID", OleDbType.BigInt)
        objCmdImport.Parameters("KlijentID").Value = (CInt(Session("KlijentID").ToString))
        objCmdImport.Connection = objConnDB
        objCmdImport.ExecuteNonQuery()

        Dim objCmdDeleteFileInfo As New OleDbCommand("DELETE FROM Fajlovi WHERE FileID = ?")
        objCmdDeleteFileInfo.Parameters.Add("FileID", OleDbType.BigInt)
        objCmdDeleteFileInfo.Parameters("FileID").Value = (CDbl(Request.QueryString("FileID")))
        objCmdDeleteFileInfo.Connection = objConnDB
        objCmdDeleteFileInfo.ExecuteNonQuery()


        objConnDB.Close()
        objConnExcel.Close()

        objConnExcel.Dispose()

        System.IO.File.Delete(fajl)

        Response.Redirect("Duznici.aspx")

    End Sub


End Class