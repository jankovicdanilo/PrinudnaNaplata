Imports System.Globalization
Imports System.IO

Public Class Partija
    Inherits System.Web.UI.Page

    Private Sub Partija_Error(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Error
        'Dim exc As Exception = Server.GetLastError


        'Server.ClearError()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session.Item("DozvoliIzmjene") = 0 Then
            Dim c As Control
            For Each c In FormView1.Controls
                If c.ID = "EditButton" Then
                    c.Visible = False
                End If
            Next
            FormView1.Visible = False
            FormView1.Enabled = False
            FormView2.Visible = True
            FormView2.Enabled = True
            Button1.Enabled = False
            Button2.Enabled = False
            Button3.Enabled = False
            Button4.Enabled = False

        Else
            FormView1.Visible = True
            FormView1.Enabled = True
            FormView2.Visible = False
            FormView2.Enabled = False
            Dim qsm As String
            qsm = Request.QueryString("view")
            If (Not String.IsNullOrEmpty(qsm)) Then
                If (qsm = "edit") Then
                    FormView1.ChangeMode(FormViewMode.Edit)
                End If
            End If
            End If

        ' make a reference to a directory
        Dim MyPath As String
        MyPath = FileIO.FileSystem.GetParentPath(Server.MapPath(Request.ServerVariables("PATH_INFO")))

        Dim di As New IO.DirectoryInfo(MyPath & "\print_templates\" & Session("KlijentID"))
        Dim diar1 As IO.FileInfo() = di.GetFiles()
        Dim dra As IO.FileInfo

        'list the names of all files in the specified directory
        If Me.cmbTemplate.Items.Count <= 1 Then
            For Each dra In diar1
                cmbTemplate.Items.Add(dra.Name)
            Next
        End If



        Dim dtFajlovi As DataTable
        dtFajlovi = New DataTable

        Dim klijentid As String = ""
        Dim partijaid As Object = Request.QueryString("ID")

        If partijaid IsNot Nothing Then

            Dim dtPartija As DataTable = CType(Me.SqlDataSource1.Select(New DataSourceSelectArguments()), DataView).ToTable()

            Dim brojpartije As String
            brojpartije = dtPartija.Rows(0)("BrojPartije")
            klijentid = dtPartija.Rows(0)("KlijentID")

            dtFajlovi.Columns.Add("Ime fajla")
            dtFajlovi.Columns.Add("Path")
            dtFajlovi.Columns.Add("Datum")
            If Not Directory.Exists(MyPath & "\\upload_fajlovi\\" & klijentid) Then
                System.IO.Directory.CreateDirectory(MyPath & "\\upload_fajlovi\\" & klijentid)
            End If

            For Each fajl In New DirectoryInfo(MyPath & "\\upload_fajlovi\\" & klijentid).GetFiles("*" & brojpartije & "*")
                Dim brojpartijefajl As String = ""
                Try
                    brojpartijefajl = CLng(Regex.Matches(fajl.Name, "[0-9]*").Item(0).Value).ToString
                Catch
                End Try
                If (brojpartijefajl = brojpartije) Then
                    dtFajlovi.Rows.Add(fajl.Name, "upload_fajlovi/" & klijentid & "/" & fajl.Name, fajl.LastWriteTime)
                End If
            Next
        End If

        dtFajlovi.DefaultView.Sort = "Datum"

        GridView17.DataSource = dtFajlovi

        GridView17.DataBind()



    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        SqlDataSource4.Insert()
        GridView7.PageIndex = GridView7.PageCount
    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        SqlDataSource5.Insert()
        GridView9.PageIndex = GridView9.PageCount
    End Sub

    Protected Sub Button3_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button3.Click
        'SqlDataSource6.Insert()
        SqlDataSource6.Insert()
        GridView11.PageIndex = GridView11.PageCount
    End Sub

    Protected Sub Button4_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button4.Click
        SqlDataSource8.Insert()
        GridView6.DataBind()
    End Sub

    Protected Sub Menu1_MenuItemClick(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs) Handles Menu1.MenuItemClick
        MultiView1.ActiveViewIndex = Menu1.SelectedItem.Value
    End Sub

    Protected Sub Button5_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button5.Click
        Response.Redirect("reports/Troskovnik.aspx?PartijaID=" & Request.QueryString("ID") & "&TroskovnikID=1")

    End Sub

    Protected Sub Button6_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button6.Click
        Response.Redirect("reports/Troskovnik.aspx?PartijaID=" & Request.QueryString("ID") & "&TroskovnikID=2")
    End Sub




    Private Sub ObradiGreske(ByRef sender As Object, ByRef e As EventArgs)
        Dim msg As String = "Message from server side"
        If TypeOf e Is System.Web.UI.WebControls.DetailsViewUpdatedEventArgs Then
            Dim ve As System.Web.UI.WebControls.DetailsViewUpdatedEventArgs
            ve = CType(e, System.Web.UI.WebControls.DetailsViewUpdatedEventArgs)
            If Not IsNothing(ve.Exception) Then
                If ve.Exception.Message.Contains("was not recognized as a valid DateTime") Then
                    msg = "Unijeli ste datum nepravilnog formata. " & vbNewLine & "Datum mora biti formata dd.mm.gggg ili gggg-mm-dd" & vbNewLine & "Ispravite unesene podatke, ili odustanite od izmjene." & vbNewLine & ve.Exception.Message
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

    Protected Sub GridView7_RowUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdatedEventArgs) Handles GridView7.RowUpdated
        ObradiGreske(sender, e)
    End Sub


    Protected Sub GridView7_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView7.RowCancelingEdit
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView9_RowUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdatedEventArgs) Handles GridView9.RowUpdated
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView9_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView9.RowCancelingEdit
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView11_RowUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdatedEventArgs) Handles GridView11.RowUpdated
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView11_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView11.RowCancelingEdit
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView6_RowUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdatedEventArgs) Handles GridView6.RowUpdated
        ObradiGreske(sender, e)
    End Sub

    Protected Sub GridView6_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView6.RowCancelingEdit
        ObradiGreske(sender, e)
    End Sub


    Protected Sub cmdStampajTemplejt_Click(ByVal sender As Object, ByVal e As EventArgs) Handles cmdStampajTemplejt.Click
        Dim myStreamReaderL1 As System.IO.StreamReader
        'Dim myStream As System.IO.StreamWriter

        Dim myStr As String
        Dim MyPath As String
        Dim OutputFileName As String

        MyPath = FileIO.FileSystem.GetParentPath(Server.MapPath(Request.ServerVariables("PATH_INFO")))

        myStreamReaderL1 = System.IO.File.OpenText(MyPath & "\print_templates\" & Session("KlijentID") & "\" & Me.cmbTemplate.SelectedItem.Text)
        myStr = myStreamReaderL1.ReadToEnd()
        myStreamReaderL1.Close()

        Dim PartijaDataReader As SqlClient.SqlDataReader
        Dim NaplataDataReader As SqlClient.SqlDataReader

        PartijaDataReader = SqlDataSource20.Select(DataSourceSelectArguments.Empty)
        NaplataDataReader = SqlDataSource22.Select(DataSourceSelectArguments.Empty)

        If PartijaDataReader.HasRows Then
            Dim i_iv_br As String
            PartijaDataReader.Read()
            If (String.IsNullOrEmpty(PartijaDataReader("ResenjeBroj"))) Then
                i_iv_br = PartijaDataReader("IVb")
            Else
                i_iv_br = PartijaDataReader("ResenjeBroj")
            End If

            Dim AdvTarifaBezPdv As String
            Dim AdvTarifaPdv As String
            Dim AdvTarifaSaPdv As String

            'If (PartijaDataReader("DodajPDVNaAdvTarifu") = 1) Then
            '    AdvTarifaBezPdv = PartijaDataReader("AdvTarifa")
            '    AdvTarifaPdv = String.Format("0.00", CDbl(PartijaDataReader("IznosDuga")) * CDbl(PartijaDataReader("PDVStopa")))
            '    AdvTarifaSaPdv = String.Format("0.00", CDbl(PartijaDataReader("IznosDuga")) * (1 + CDbl(PartijaDataReader("PDVStopa"))))
            'Else
            AdvTarifaBezPdv = PartijaDataReader("AdvTarifaBezPdv")
            AdvTarifaPdv = PartijaDataReader("AdvTarifaPdv")
            AdvTarifaSaPdv = PartijaDataReader("AdvTarifaSaPdv")

            'End If

            myStr = myStr.Replace("##odlaganje_do##", GetRtfUnicodeEscapedString(PartijaDataReader("OdlaganjeDo")))
            myStr = myStr.Replace("##i_iv_br##", GetRtfUnicodeEscapedString(PartijaDataReader("I_Iv_br")))
            myStr = myStr.Replace("##broj_partije##", GetRtfUnicodeEscapedString(PartijaDataReader("BrojPartije")))
            myStr = myStr.Replace("##resenje_broj##", GetRtfUnicodeEscapedString(PartijaDataReader("ResenjeBroj")))
            myStr = myStr.Replace("##dug_od##", GetRtfUnicodeEscapedString(PartijaDataReader("DugOd")))
            myStr = myStr.Replace("##dug_do##", GetRtfUnicodeEscapedString(PartijaDataReader("DugDo")))
            myStr = myStr.Replace("##iznos_duga##", GetRtfUnicodeEscapedString(PartijaDataReader("IznosDuga")))
            myStr = myStr.Replace("##adv_tarifa_bez_pdv##", GetRtfUnicodeEscapedString(AdvTarifaBezPdv))
            myStr = myStr.Replace("##adv_tarifa_pdv##", GetRtfUnicodeEscapedString(AdvTarifaPdv))
            myStr = myStr.Replace("##adv_tarifa##", GetRtfUnicodeEscapedString(AdvTarifaSaPdv))
            myStr = myStr.Replace("##sudske_takse##", GetRtfUnicodeEscapedString(PartijaDataReader("SudskeTakse")))
            myStr = myStr.Replace("##trenutni_dug##", GetRtfUnicodeEscapedString(PartijaDataReader("TrenutniDug")))
            myStr = myStr.Replace("##platio_iznos##", GetRtfUnicodeEscapedString(PartijaDataReader("PlatioIznos")))
            myStr = myStr.Replace("##predato_dana##", GetRtfUnicodeEscapedString(PartijaDataReader("PredatoDana")))
            myStr = myStr.Replace("##doneto_dana##", GetRtfUnicodeEscapedString(PartijaDataReader("DonetoDana")))
            myStr = myStr.Replace("##primio_dana##", GetRtfUnicodeEscapedString(PartijaDataReader("PrimioDana")))
            myStr = myStr.Replace("##napomena_napomena##", GetRtfUnicodeEscapedString(PartijaDataReader("Napomena")))
            myStr = myStr.Replace("##spojen_uibroj##", GetRtfUnicodeEscapedString(PartijaDataReader("SpojenUIBroj")))
            myStr = myStr.Replace("##ivb##", GetRtfUnicodeEscapedString(PartijaDataReader("IVb")))
            myStr = myStr.Replace("##pb##", GetRtfUnicodeEscapedString(PartijaDataReader("Pb")))
            myStr = myStr.Replace("##duznik_ime##", GetRtfUnicodeEscapedString(PartijaDataReader("Ime")))
            myStr = myStr.Replace("##ukupan_dug##", GetRtfUnicodeEscapedString(PartijaDataReader("UkupanDug")))
            myStr = myStr.Replace("##dug_adv##", GetRtfUnicodeEscapedString(PartijaDataReader("DugAdv")))
            myStr = myStr.Replace("##dug_pov##", GetRtfUnicodeEscapedString(PartijaDataReader("DugPov")))
            myStr = myStr.Replace("##sud_naziv##", GetRtfUnicodeEscapedString(PartijaDataReader("SudNaziv")))
            myStr = myStr.Replace("##jmbg##", GetRtfUnicodeEscapedString(PartijaDataReader("JMBG")))
            myStr = myStr.Replace("##reg_br##", GetRtfUnicodeEscapedString(PartijaDataReader("RegBr")))
            myStr = myStr.Replace("##duznik_adresa##", GetRtfUnicodeEscapedString(PartijaDataReader("Adresa")))
            myStr = myStr.Replace("##duznik_mjesto##", GetRtfUnicodeEscapedString(PartijaDataReader("Mjesto")))
            myStr = myStr.Replace("##jmbg_reg_br##", GetRtfUnicodeEscapedString(PartijaDataReader("JMBGRegBr")))
            myStr = myStr.Replace("##povjerilac##", GetRtfUnicodeEscapedString(PartijaDataReader("KlijentNaziv")))
            myStr = myStr.Replace("##racun_povjerioca##", GetRtfUnicodeEscapedString(PartijaDataReader("Racun")))
            myStr = myStr.Replace("##zaveden_kod_pov##", GetRtfUnicodeEscapedString(PartijaDataReader("ZavedenKodPov")))
            myStr = myStr.Replace("##osnovni_dug##", GetRtfUnicodeEscapedString(PartijaDataReader("OsnovniDug")))
            myStr = myStr.Replace("##adv_tarifa_predlog##", GetRtfUnicodeEscapedString(PartijaDataReader("AdvTarifaPredlog")))
            myStr = myStr.Replace("##sudske_takse##", GetRtfUnicodeEscapedString(PartijaDataReader("SudskeTakse")))
            myStr = myStr.Replace("##licni_broj##", GetRtfUnicodeEscapedString(PartijaDataReader("LicniBroj")))
            myStr = myStr.Replace("##nekretnina##", GetRtfUnicodeEscapedString(PartijaDataReader("Nekretnina")))
            myStr = myStr.Replace("##preduzece_naziv##", GetRtfUnicodeEscapedString(PartijaDataReader("PreduzeceNaziv")))
            myStr = myStr.Replace("##preduzece_adresa##", GetRtfUnicodeEscapedString(PartijaDataReader("PreduzeceAdresa")))
            myStr = myStr.Replace("##preduzece_pib##", GetRtfUnicodeEscapedString(PartijaDataReader("PreduzecePIB")))
            myStr = myStr.Replace("##dokaz##", GetRtfUnicodeEscapedString(PartijaDataReader("Dokaz")))
            myStr = myStr.Replace("##pozvati_se_na##", GetRtfUnicodeEscapedString(PartijaDataReader("PozvatiSeNa")))
            myStr = myStr.Replace("##vozila##", GetRtfUnicodeEscapedString(PartijaDataReader("Vozila")))
            myStr = myStr.Replace("##datum##", GetRtfUnicodeEscapedString(Format(Now.ToLocalTime(), "dd.MM.yyyy.")))
            myStr = myStr.Replace("##clanovi_domacinstva##", GetRtfUnicodeEscapedString(PartijaDataReader("ClanoviDomacinstva")))
            myStr = myStr.Replace("##spisak_firmi##", GetRtfUnicodeEscapedString(PartijaDataReader("SpisakFirmi")))

            Dim NaplataBanka As String
            Dim NaplataBlagajne As String
            Dim NaplataVlasnistvo As String
            Dim NaplataPojedinacno As String
            Dim Naplata As String
            Dim NaplataSamoNekretnina As String

            Dim newline As String = "}{\rtlch\fcs1 \af0\afs20 \ltrch\fcs0 \f37\fs20\insrsid11028091\par }{\rtlch\fcs1 \af0\afs20 \ltrch\fcs0 \f37\fs20\insrsid6037075\charrsid11028091 "

            Naplata = ""


            NaplataBanka = ""
            NaplataBlagajne = ""
            NaplataVlasnistvo = ""
            NaplataSamoNekretnina = ""

            If NaplataDataReader.HasRows Then
                Dim index_preduzece As Integer
                Dim index_licnibroj As Integer
                Dim index_nekretnina As Integer
                Dim index_vozilo As Integer
                index_preduzece = NaplataDataReader.GetOrdinal("Preduzece")
                index_licnibroj = NaplataDataReader.GetOrdinal("LicniBroj")
                index_nekretnina = NaplataDataReader.GetOrdinal("Nekretnina")
                index_vozilo = NaplataDataReader.GetOrdinal("Vozila")

                While (NaplataDataReader.Read())

                    If Not NaplataDataReader.IsDBNull(index_preduzece) Then
                        If Not String.IsNullOrEmpty(NaplataDataReader("Preduzece")) Then
                            NaplataPojedinacno = My.Settings.NaplataFirma
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", NaplataDataReader("Ime"))
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##firma_pojedinacno##", NaplataDataReader("Preduzece"))
                            If NaplataBlagajne <> "" Then NaplataBlagajne = NaplataBlagajne + newline
                            NaplataBlagajne = NaplataBlagajne + NaplataPojedinacno
                        End If
                    End If
                    If Not NaplataDataReader.IsDBNull(index_licnibroj) Then
                        If Not String.IsNullOrEmpty(NaplataDataReader("LicniBroj")) Then
                            NaplataPojedinacno = My.Settings.NaplataPenzija
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", NaplataDataReader("Ime"))
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##licni_broj_pojedinacno##", NaplataDataReader("LicniBroj"))
                            If NaplataBlagajne <> "" Then NaplataBlagajne = NaplataBlagajne + newline
                            NaplataBlagajne = NaplataBlagajne + NaplataPojedinacno
                        End If
                    End If
                    If Not NaplataDataReader.IsDBNull(index_nekretnina) Then
                        If Not String.IsNullOrEmpty(NaplataDataReader("Nekretnina")) Then
                            NaplataPojedinacno = My.Settings.NaplataNekretnina
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", NaplataDataReader("Ime"))
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##nekretnina_pojedinacno##", NaplataDataReader("Nekretnina"))
                            If NaplataVlasnistvo <> "" Then NaplataVlasnistvo = NaplataVlasnistvo + newline
                            NaplataVlasnistvo = NaplataVlasnistvo + NaplataPojedinacno
                        End If
                    End If
                    If Not NaplataDataReader.IsDBNull(index_nekretnina) Then
                        If Not String.IsNullOrEmpty(NaplataDataReader("Nekretnina")) Then
                            If NaplataSamoNekretnina = "" Then
                                NaplataPojedinacno = My.Settings.NaplataSamoNekretnina
                            Else
                                NaplataPojedinacno = My.Settings.NaplataNekretnina
                            End If
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", NaplataDataReader("Ime"))
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##nekretnina_pojedinacno##", NaplataDataReader("Nekretnina"))
                            If NaplataSamoNekretnina <> "" Then NaplataSamoNekretnina = NaplataSamoNekretnina + newline
                            NaplataSamoNekretnina = NaplataSamoNekretnina + NaplataPojedinacno
                        End If
                    End If
                    If Not NaplataDataReader.IsDBNull(index_vozilo) Then
                        If Not String.IsNullOrEmpty(NaplataDataReader("Vozila")) Then
                            NaplataPojedinacno = My.Settings.NaplataVozilo
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", NaplataDataReader("Ime"))
                            NaplataPojedinacno = NaplataPojedinacno.Replace("##vozilo_pojedinacno##", NaplataDataReader("Vozila"))
                            If NaplataVlasnistvo <> "" Then NaplataVlasnistvo = NaplataVlasnistvo + newline
                            NaplataVlasnistvo = NaplataVlasnistvo + NaplataPojedinacno
                        End If
                    End If
                End While
            End If

            'If (NaplataBlagajne <> "") Then NaplataBlagajne = NaplataBlagajne + newline + My.Settings.NaplataZabranjuje
            If (NaplataBlagajne <> "" And NaplataVlasnistvo <> "") Then NaplataBlagajne = NaplataBlagajne + newline



            Naplata = NaplataBlagajne ' + NaplataVlasnistvo

            If (Naplata = "") Then
                Naplata = My.Settings.NaplataBanka
            Else

                If (Naplata <> "") Then Naplata = newline + Naplata + newline + My.Settings.NaplataZabranjuje
            End If



            myStr = myStr.Replace("##naplata_banka##", GetRtfUnicodeEscapedString(NaplataBanka))
            myStr = myStr.Replace("##naplata##", GetRtfUnicodeEscapedString(Naplata))
            myStr = myStr.Replace("##naplata_blagajne##", GetRtfUnicodeEscapedString(NaplataBlagajne))
            myStr = myStr.Replace("##naplata_vlasnistvo##", GetRtfUnicodeEscapedString(NaplataVlasnistvo))
            myStr = myStr.Replace("##naplata_samo_nekretnina##", GetRtfUnicodeEscapedString(NaplataSamoNekretnina))

            NaplataDataReader.Close()

            Dim strIme As String
            strIme = Replace(Replace(Replace(PartijaDataReader("Ime") & ".rtf", """", ""), ",", ""), ";", "")

            For Each c In IO.Path.GetInvalidFileNameChars
                strIme = strIme.Replace(c, "")
            Next

            OutputFileName = "Za štampu - " & PartijaDataReader("BrojPartije") & " " & strIme

            PartijaDataReader.Close()

            'Save myStr
            'myStream = System.IO.File.CreateText("C:\FileOut.txt")
            'myStream.WriteLine(myStr)
            'myStream.Close()

            Response.Clear()

            Response.ContentType = "application/rtf"
            Response.AddHeader("content-disposition", "filename=" & OutputFileName)

            '// write string data to Response.OutputStream here
            Response.Write(myStr)

            Response.End()
        End If
    End Sub
    Public Function GetRtfUnicodeEscapedString(ByVal s As String) As String
        Dim enumerator = StringInfo.GetTextElementEnumerator(s)
        Dim sb = New StringBuilder()

        While enumerator.MoveNext()
            Dim unicodeChar = enumerator.GetTextElement()
            Dim codePoint = Char.ConvertToUtf32(unicodeChar, 0)
            If codePoint < &H80 Then
                sb.Append(unicodeChar)
            ElseIf codePoint < &HFFFF Then
                sb.Append("\u").Append(CStr(AscW(unicodeChar)) & "?")
            Else
                '    sb.Append("\u").Append((codePoint And &HFFFF).ToString("x4"))
                '    sb.Append("\u").Append(((codePoint >> 16) And &HFFFF).ToString("x4"))
            End If
        End While

        Return sb.ToString()
    End Function

    Protected Sub cmdStampajTemplejt0_Click(ByVal sender As Object, ByVal e As EventArgs) Handles cmdStampajTemplejt0.Click

        Dim PartijaDataReader As SqlClient.SqlDataReader
        Dim Penzioner As Boolean
        Dim Zaposlen As Boolean
        Dim ImaNekretninu As Boolean
        Dim PravnoLice As Boolean
        Dim ImaVozilo As Boolean
        Dim DefaultTemplateName As String

        PartijaDataReader = SqlDataSource20.Select(DataSourceSelectArguments.Empty)

        If PartijaDataReader.HasRows Then

            PartijaDataReader.Read()
            If CStr(PartijaDataReader("Vozila")) = "" Then
                ImaVozilo = False
            Else
                ImaVozilo = True
            End If
            If CStr(PartijaDataReader("LicniBroj")) = "" Then
                Penzioner = False
            Else
                Penzioner = True
            End If
            If CStr(PartijaDataReader("Nekretnina")) = "" Then
                ImaNekretninu = False
            Else
                ImaNekretninu = True
            End If
            If CStr(PartijaDataReader("SpisakFirmi")) = "" Then
                Zaposlen = False
            Else
                Zaposlen = True
            End If
            If CStr(PartijaDataReader("RegBr")) = "" Then
                PravnoLice = False
            Else
                PravnoLice = True
            End If


            If PravnoLice Then
                If ImaVozilo Then
                    DefaultTemplateName = "Predlog za izvrsenje pravna lica sa vozilom.rtf"
                Else
                    DefaultTemplateName = "Predlog za izvrsenje pravna lica bez vozila.rtf"
                End If

            Else
                DefaultTemplateName = "Predlog za izvrsenje fizicka lica.rtf"
                'If ImaNekretninu Then
                '    If Zaposlen Then
                '        If ImaVozilo Then
                '            DefaultTemplateName = "Predlog za izvrsenje zaposleni-sa nekretninom sa vozilom.rtf"
                '        Else
                '            DefaultTemplateName = "Predlog za izvrsenje zaposleni-sa nekretninom bez vozila.rtf"
                '        End If

                '    ElseIf Penzioner Then
                '        If ImaVozilo Then
                '            DefaultTemplateName = "Predlog za izvrsenje penzioneri-sa nekretninom sa vozilom.rtf"
                '        Else
                '            DefaultTemplateName = "Predlog za izvrsenje penzioneri-sa nekretninom bez vozila.rtf"
                '        End If

                '    Else
                '        If ImaVozilo Then
                '            DefaultTemplateName = "Predlog za izvrsenje nezaposleni i nepenzioneri-sa nekretninom sa vozilom.rtf"
                '        Else
                '            DefaultTemplateName = "Predlog za izvrsenje nezaposleni i nepenzioneri-sa nekretninom bez vozila.rtf"
                '        End If

                '    End If
                'Else
                '    If Zaposlen Then
                '        If ImaVozilo Then
                '            DefaultTemplateName = "Predlog za izvrsenje zaposleni-bez nekretnine sa vozilom.rtf"
                '        Else
                '            DefaultTemplateName = "Predlog za izvrsenje zaposleni-bez nekretnine bez vozila.rtf"
                '        End If

                '    ElseIf Penzioner Then
                '        If ImaVozilo Then
                '            DefaultTemplateName = "Predlog za izvrsenje penzioneri-bez nekretnine sa vozilom.rtf"
                '        Else
                '            DefaultTemplateName = "Predlog za izvrsenje penzioneri-bez nekretnine bez vozila.rtf"
                '        End If

                '    Else
                '        If ImaVozilo Then
                '            DefaultTemplateName = "Predlog za izvrsenje nezaposleni i nepenzioneri-bez nekretnine sa vozilom.rtf"
                '        Else
                '            DefaultTemplateName = "Predlog za izvrsenje nezaposleni i nepenzioneri-bez nekretnine bez vozila.rtf"
                '        End If

                '    End If
                'End If

            End If

            Me.cmbTemplate.SelectedIndex = cmbTemplate.Items.IndexOf((cmbTemplate.Items.FindByText(DefaultTemplateName)))

        End If
    End Sub


    Protected Sub FormView2_PageIndexChanging(sender As Object, e As FormViewPageEventArgs) Handles FormView2.PageIndexChanging

    End Sub


End Class