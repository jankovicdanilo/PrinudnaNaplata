using System;
using System.Text;
using System.Web.UI;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Fakture : Page
    {
        public Fakture()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(Request.QueryString["FakturaID"]) & !string.IsNullOrWhiteSpace(Request.QueryString["Vrsta"]))
            {
                System.IO.StreamReader myStreamReaderL1;
                // Dim myStream As System.IO.StreamWriter

                string myStr;
                string MyPath;
                string OutputFileName;
                string strTemplateFileName;
                string strVrstaFajla;
                string strInvoiceItem;
                string strInvoiceItems;
                string strNewInvoiceItem;
                string strNaziv;
                string strBroj;
                decimal TotalWithVAT;
                decimal TotalNoVAT;
                decimal TotalVAT;
                decimal VATPercent;
                MyPath = Microsoft.VisualBasic.FileIO.FileSystem.GetParentPath(Server.MapPath(Request.ServerVariables["PATH_INFO"]));
                if (Request.QueryString["Vrsta"] == "Faktura")
                {
                    strTemplateFileName = "faktura.rtf";
                    strVrstaFajla = "račun";
                }
                else if (Request.QueryString["Vrsta"] == "Profaktura")
                {
                    strTemplateFileName = "profaktura.rtf";
                    strVrstaFajla = "predračun";
                }
                else
                {
                    return;
                }

                myStreamReaderL1 = System.IO.File.OpenText(MyPath + @"\invoice_templates\" + strTemplateFileName);
                myStr = myStreamReaderL1.ReadToEnd();
                myStreamReaderL1.Close();
                strInvoiceItem = Strings.Mid(myStr, Strings.InStr(myStr, "##ITEMBEGIN##"), Strings.InStr(myStr, "##ITEMEND##") - Strings.InStr(myStr, "##ITEMBEGIN##")).Replace("##ITEMBEGIN##", "");
                myStr = Strings.Left(myStr, Strings.InStr(myStr, "##ITEMBEGIN##") - 1) + Strings.Mid(myStr, Strings.InStr(myStr, "##ITEMEND##"));
                strInvoiceItems = "";
                TotalNoVAT = 0m;
                TotalVAT = 0m;
                TotalWithVAT = 0m;
                bool DodajPDV;
                System.Data.SqlClient.SqlDataReader FakturaDataReader;
                if (Request.QueryString["Vrsta"] == "Faktura")
                {
                    FakturaDataReader = (System.Data.SqlClient.SqlDataReader)SqlDataSource5.Select(DataSourceSelectArguments.Empty);
                }
                else if (Request.QueryString["Vrsta"] == "Profaktura")
                {
                    FakturaDataReader = (System.Data.SqlClient.SqlDataReader)SqlDataSource6.Select(DataSourceSelectArguments.Empty);
                }
                else
                {
                    return;
                }

                if (FakturaDataReader.HasRows)
                {
                    FakturaDataReader.Read();
                    strNaziv = Conversions.ToString(FakturaDataReader["Naziv"]);
                    if (strVrstaFajla == "račun")
                    {
                        myStr = myStr.Replace("##broj##", GetRtfUnicodeEscapedString(Conversions.ToString(FakturaDataReader["BrojFakture"])));
                        myStr = myStr.Replace("##datum##", GetRtfUnicodeEscapedString(Strings.Format(FakturaDataReader["Datum"], "dd.MM.yyyy.")));
                        strBroj = Conversions.ToString(FakturaDataReader["BrojFakture"]);
                    }
                    else
                    {
                        myStr = myStr.Replace("##broj##", GetRtfUnicodeEscapedString(Conversions.ToString(FakturaDataReader["BrojProfakture"])));
                        myStr = myStr.Replace("##datum##", GetRtfUnicodeEscapedString(Strings.Format(FakturaDataReader["DatumProfakture"], "dd.MM.yyyy.")));
                        strBroj = Conversions.ToString(FakturaDataReader["BrojProfakture"]);
                    }

                    myStr = myStr.Replace("##duznik##", GetRtfUnicodeEscapedString(Conversions.ToString(FakturaDataReader["Naziv"])));
                    myStr = myStr.Replace("##adresa##", GetRtfUnicodeEscapedString(Conversions.ToString(FakturaDataReader["Adresa"])));
                    myStr = myStr.Replace("##pib##", GetRtfUnicodeEscapedString(Conversions.ToString(FakturaDataReader["PIB"])));
                    myStr = myStr.Replace("##pdv##", GetRtfUnicodeEscapedString(Conversions.ToString(FakturaDataReader["PDV"])));
                    myStr = myStr.Replace("##valuta##", GetRtfUnicodeEscapedString(Strings.Format(FakturaDataReader["Valuta"], "dd.MM.yyyy.")));
                    strNewInvoiceItem = strInvoiceItem;
                    strNewInvoiceItem = strNewInvoiceItem.Replace("##OPIS##", GetRtfUnicodeEscapedString(Conversions.ToString(FakturaDataReader["Opis"])));
                    strNewInvoiceItem = strNewInvoiceItem.Replace("##KOL##", GetRtfUnicodeEscapedString("1"));
                    strNewInvoiceItem = strNewInvoiceItem.Replace("##CIJ##", GetRtfUnicodeEscapedString(Strings.Format(Conversions.ToDouble(FakturaDataReader["IznosZaFakturu"]), "0.00")));
                    strNewInvoiceItem = strNewInvoiceItem.Replace("##IZN##", GetRtfUnicodeEscapedString(Strings.Format(Conversions.ToDouble(FakturaDataReader["IznosZaFakturu"]), "0.00")));
                    strInvoiceItems = strInvoiceItems + strNewInvoiceItem;
                    DodajPDV = Conversions.ToBoolean(FakturaDataReader["DodajPDV"]);
                    if (DodajPDV)
                    {
                        TotalNoVAT = Conversions.ToDecimal(TotalNoVAT + (decimal)FakturaDataReader["IznosZaFakturu"]);
                    }
                    else
                    {
                        TotalWithVAT = Conversions.ToDecimal(TotalWithVAT + (decimal)FakturaDataReader["IznosZaFakturu"]);
                    }

                    VATPercent = Conversions.ToDecimal(FakturaDataReader["PDVStopa"]);
                    while (FakturaDataReader.Read())
                    {
                        strNewInvoiceItem = strInvoiceItem;
                        strNewInvoiceItem = strNewInvoiceItem.Replace("##OPIS##", GetRtfUnicodeEscapedString(Conversions.ToString(FakturaDataReader["Opis"])));
                        strNewInvoiceItem = strNewInvoiceItem.Replace("##KOL##", GetRtfUnicodeEscapedString("1"));
                        strNewInvoiceItem = strNewInvoiceItem.Replace("##CIJ##", GetRtfUnicodeEscapedString(Strings.Format(Conversions.ToDouble(FakturaDataReader["IznosZaFakturu"]), "0.00")));
                        strNewInvoiceItem = strNewInvoiceItem.Replace("##IZN##", GetRtfUnicodeEscapedString(Strings.Format(Conversions.ToDouble(FakturaDataReader["IznosZaFakturu"]), "0.00")));
                        strInvoiceItems = strInvoiceItems + strNewInvoiceItem;
                        if (DodajPDV)
                        {
                            TotalNoVAT = Conversions.ToDecimal(TotalNoVAT + (decimal)FakturaDataReader["IznosZaFakturu"]);
                        }
                        else
                        {
                            TotalWithVAT = Conversions.ToDecimal(TotalWithVAT + (decimal)FakturaDataReader["IznosZaFakturu"]);
                        }
                    }

                    if (DodajPDV)
                    {
                        TotalWithVAT = Math.Round(TotalNoVAT * (1m + VATPercent), 2);
                        TotalVAT = TotalWithVAT - TotalNoVAT;
                    }
                    else
                    {
                        TotalNoVAT = Math.Round(TotalWithVAT / (1m + VATPercent), 2);
                        TotalVAT = TotalWithVAT - TotalNoVAT;
                    }

                    myStr = myStr.Replace("##BEZPDV##", GetRtfUnicodeEscapedString(Strings.Format(TotalNoVAT, "0.00")));
                    myStr = myStr.Replace("##PDV##", GetRtfUnicodeEscapedString(Strings.Format(TotalVAT, "0.00")));
                    myStr = myStr.Replace("##SAPDV##", GetRtfUnicodeEscapedString(Strings.Format(TotalWithVAT, "0.00")));
                    myStr = myStr.Replace("PDV 19%", GetRtfUnicodeEscapedString("PDV " + Strings.Format(VATPercent * 100m, "00") + "%"));
                    myStr = myStr.Replace("##ITEMEND##", strInvoiceItems);
                    string strIme;
                    strIme = Strings.Replace(Strings.Replace(Strings.Replace(strNaziv + " - " + strVrstaFajla + " " + strBroj + ".rtf", "\"", ""), ",", ""), ";", "");
                    foreach (var c in System.IO.Path.GetInvalidFileNameChars())
                        strIme = strIme.Replace(Conversions.ToString(c), "");
                    OutputFileName = "Za štampu - " + strIme;
                    FakturaDataReader.Close();

                    // Save myStr
                    // myStream = System.IO.File.CreateText("C:\FileOut.txt")
                    // myStream.WriteLine(myStr)
                    // myStream.Close()

                    Response.Clear();
                    Response.ContentType = "application/rtf";
                    Response.AddHeader("content-disposition", "filename=" + OutputFileName);

                    // // write string data to Response.OutputStream here
                    Response.Write(myStr);
                    Response.End();
                }
            }
        }

        public string GetRtfUnicodeEscapedString(string s)
        {
            var enumerator = System.Globalization.StringInfo.GetTextElementEnumerator(s);
            var sb = new StringBuilder();
            while (enumerator.MoveNext())
            {
                string unicodeChar = enumerator.GetTextElement();
                int codePoint = char.ConvertToUtf32(unicodeChar, 0);
                if (codePoint < 0x80)
                {
                    sb.Append(unicodeChar);
                }
                else if (codePoint < 0xFFFF)
                {
                    sb.Append(@"\u").Append(Strings.AscW(unicodeChar).ToString() + "?");
                }
                else
                {
                    // sb.Append("\u").Append((codePoint And &HFFFF).ToString("x4"))
                    // sb.Append("\u").Append(((codePoint >> 16) And &HFFFF).ToString("x4"))
                }
            }

            return sb.ToString();
        }
    }
}