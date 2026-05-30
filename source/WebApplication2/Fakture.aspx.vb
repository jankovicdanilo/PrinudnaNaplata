Public Class Fakture
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Not String.IsNullOrWhiteSpace(Request.QueryString("FakturaID"))) And Not (String.IsNullOrWhiteSpace(Request.QueryString("Vrsta"))) Then
            Dim myStreamReaderL1 As System.IO.StreamReader
            'Dim myStream As System.IO.StreamWriter

            Dim myStr As String
            Dim MyPath As String
            Dim OutputFileName As String
            Dim strTemplateFileName As String
            Dim strVrstaFajla As String

            Dim strInvoiceItem As String
            Dim strInvoiceItems As String
            Dim strNewInvoiceItem As String

            Dim strNaziv As String
            Dim strBroj As String

            Dim TotalWithVAT As Decimal
            Dim TotalNoVAT As Decimal
            Dim TotalVAT As Decimal
            Dim VATPercent As Decimal

            MyPath = FileIO.FileSystem.GetParentPath(Server.MapPath(Request.ServerVariables("PATH_INFO")))

            If Request.QueryString("Vrsta") = "Faktura" Then
                strTemplateFileName = "faktura.rtf"
                strVrstaFajla = "račun"
            ElseIf Request.QueryString("Vrsta") = "Profaktura" Then
                strTemplateFileName = "profaktura.rtf"
                strVrstaFajla = "predračun"
            Else
                Exit Sub
            End If

            myStreamReaderL1 = System.IO.File.OpenText(MyPath & "\invoice_templates\" & strTemplateFileName)
            myStr = myStreamReaderL1.ReadToEnd()
            myStreamReaderL1.Close()

            strInvoiceItem = Mid(myStr, InStr(myStr, "##ITEMBEGIN##"), InStr(myStr, "##ITEMEND##") - InStr(myStr, "##ITEMBEGIN##")).Replace("##ITEMBEGIN##", "")

            myStr = Left(myStr, InStr(myStr, "##ITEMBEGIN##") - 1) & Mid(myStr, InStr(myStr, "##ITEMEND##"))

            strInvoiceItems = ""

            TotalNoVAT = 0
            TotalVAT = 0
            TotalWithVAT = 0
            Dim DodajPDV As Boolean

            Dim FakturaDataReader As SqlClient.SqlDataReader

            If Request.QueryString("Vrsta") = "Faktura" Then
                FakturaDataReader = SqlDataSource5.Select(DataSourceSelectArguments.Empty)
            ElseIf Request.QueryString("Vrsta") = "Profaktura" Then
                FakturaDataReader = SqlDataSource6.Select(DataSourceSelectArguments.Empty)
            Else
                Return
            End If

            If FakturaDataReader.HasRows Then

                FakturaDataReader.Read()
                strNaziv = FakturaDataReader("Naziv")
                If strVrstaFajla = "račun" Then
                    myStr = myStr.Replace("##broj##", GetRtfUnicodeEscapedString(FakturaDataReader("BrojFakture")))
                    myStr = myStr.Replace("##datum##", GetRtfUnicodeEscapedString(Format(FakturaDataReader("Datum"), "dd.MM.yyyy.")))
                    strBroj = FakturaDataReader("BrojFakture")
                Else
                    myStr = myStr.Replace("##broj##", GetRtfUnicodeEscapedString(FakturaDataReader("BrojProfakture")))
                    myStr = myStr.Replace("##datum##", GetRtfUnicodeEscapedString(Format(FakturaDataReader("DatumProfakture"), "dd.MM.yyyy.")))
                    strBroj = FakturaDataReader("BrojProfakture")
                End If
                myStr = myStr.Replace("##duznik##", GetRtfUnicodeEscapedString(FakturaDataReader("Naziv")))
                myStr = myStr.Replace("##adresa##", GetRtfUnicodeEscapedString(FakturaDataReader("Adresa")))
                myStr = myStr.Replace("##pib##", GetRtfUnicodeEscapedString(FakturaDataReader("PIB")))
                myStr = myStr.Replace("##pdv##", GetRtfUnicodeEscapedString(FakturaDataReader("PDV")))
                myStr = myStr.Replace("##valuta##", GetRtfUnicodeEscapedString(Format(FakturaDataReader("Valuta"), "dd.MM.yyyy.")))

                strNewInvoiceItem = strInvoiceItem
                strNewInvoiceItem = strNewInvoiceItem.Replace("##OPIS##", GetRtfUnicodeEscapedString(FakturaDataReader("Opis")))
                strNewInvoiceItem = strNewInvoiceItem.Replace("##KOL##", GetRtfUnicodeEscapedString("1"))
                strNewInvoiceItem = strNewInvoiceItem.Replace("##CIJ##", GetRtfUnicodeEscapedString(Format(CDbl(FakturaDataReader("IznosZaFakturu")), "0.00")))
                strNewInvoiceItem = strNewInvoiceItem.Replace("##IZN##", GetRtfUnicodeEscapedString(Format(CDbl(FakturaDataReader("IznosZaFakturu")), "0.00")))
                strInvoiceItems = strInvoiceItems & strNewInvoiceItem

                DodajPDV = FakturaDataReader("DodajPDV")

                If DodajPDV Then
                    TotalNoVAT += FakturaDataReader("IznosZaFakturu")
                Else
                    TotalWithVAT += FakturaDataReader("IznosZaFakturu")
                End If
                VATPercent = FakturaDataReader("PDVStopa")

                While (FakturaDataReader.Read())
                    strNewInvoiceItem = strInvoiceItem
                    strNewInvoiceItem = strNewInvoiceItem.Replace("##OPIS##", GetRtfUnicodeEscapedString(FakturaDataReader("Opis")))
                    strNewInvoiceItem = strNewInvoiceItem.Replace("##KOL##", GetRtfUnicodeEscapedString("1"))
                    strNewInvoiceItem = strNewInvoiceItem.Replace("##CIJ##", GetRtfUnicodeEscapedString(Format(CDbl(FakturaDataReader("IznosZaFakturu")), "0.00")))
                    strNewInvoiceItem = strNewInvoiceItem.Replace("##IZN##", GetRtfUnicodeEscapedString(Format(CDbl(FakturaDataReader("IznosZaFakturu")), "0.00")))
                    strInvoiceItems = strInvoiceItems & strNewInvoiceItem
                    If DodajPDV Then
                        TotalNoVAT += FakturaDataReader("IznosZaFakturu")
                    Else
                        TotalWithVAT += FakturaDataReader("IznosZaFakturu")
                    End If
                End While

                If DodajPDV Then
                    TotalWithVAT = Math.Round(TotalNoVAT * (1 + VATPercent), 2)
                    TotalVAT = TotalWithVAT - TotalNoVAT
                Else
                    TotalNoVAT = Math.Round(TotalWithVAT / (1 + VATPercent), 2)
                    TotalVAT = TotalWithVAT - TotalNoVAT
                End If

                myStr = myStr.Replace("##BEZPDV##", GetRtfUnicodeEscapedString(Format(TotalNoVAT, "0.00")))
                myStr = myStr.Replace("##PDV##", GetRtfUnicodeEscapedString(Format(TotalVAT, "0.00")))
                myStr = myStr.Replace("##SAPDV##", GetRtfUnicodeEscapedString(Format(TotalWithVAT, "0.00")))
                myStr = myStr.Replace("PDV 19%", GetRtfUnicodeEscapedString("PDV " & Format(VATPercent * 100, "00") & "%"))

                myStr = myStr.Replace("##ITEMEND##", strInvoiceItems)

                Dim strIme As String


                strIme = Replace(Replace(Replace(strNaziv & " - " & strVrstaFajla & " " & strBroj & ".rtf", """", ""), ",", ""), ";", "")

                For Each c In IO.Path.GetInvalidFileNameChars
                    strIme = strIme.Replace(c, "")
                Next

                OutputFileName = "Za štampu - " & strIme

                FakturaDataReader.Close()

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
        End If
    End Sub
    Public Function GetRtfUnicodeEscapedString(ByVal s As String) As String
        Dim enumerator = Globalization.StringInfo.GetTextElementEnumerator(s)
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


End Class