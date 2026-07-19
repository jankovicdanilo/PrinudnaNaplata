using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Partija : Page
    {
        public Partija()
        {
            this.Error += Partija_Error;
            this.Load += Page_Load;
        }

        private void Partija_Error(object sender, EventArgs e)
        {
            // Dim exc As Exception = Server.GetLastError


            // Server.ClearError()
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                foreach (Control c in FormView1.Controls)
                {
                    if (c.ID == "EditButton")
                    {
                        c.Visible = false;
                    }
                }

                Button7.Visible = false;
                Button7.Enabled = false;

                FormView1.Visible = false;
                FormView1.Enabled = false;
                FormView2.Visible = true;
                FormView2.Enabled = true;
                Button1.Enabled = false;
                Button2.Enabled = false;
                Button3.Enabled = false;
                Button4.Enabled = false;
            }
            else
            {
                Button7.Visible = true;
                Button7.Enabled = true;

                FormView1.Visible = true;
                FormView1.Enabled = true;
                FormView2.Visible = false;
                FormView2.Enabled = false;
                string qsm;
                qsm = Request.QueryString["view"];
                if (!string.IsNullOrEmpty(qsm))
                {
                    if (qsm == "edit")
                    {
                        FormView1.ChangeMode(FormViewMode.Edit);
                    }
                }
            }

            // make a reference to a directory
            string MyPath;
            MyPath = Microsoft.VisualBasic.FileIO.FileSystem.GetParentPath(Server.MapPath(Request.ServerVariables["PATH_INFO"]));
            var di = new DirectoryInfo(Conversions.ToString(Operators.ConcatenateObject(MyPath + @"\print_templates\", Session["KlijentID"])));
            var diar1 = di.GetFiles();

            // list the names of all files in the specified directory
            if (cmbTemplate.Items.Count <= 1)
            {
                foreach (var dra in diar1)
                    cmbTemplate.Items.Add(dra.Name);
            }

            DataTable dtFajlovi;
            dtFajlovi = new DataTable();
            string klijentid = "";
            object partijaid = Request.QueryString["ID"];
            if (partijaid is object)
            {
                var dtPartija = ((DataView)SqlDataSource1.Select(new DataSourceSelectArguments())).ToTable();
                string brojpartije;
                brojpartije = Conversions.ToString(dtPartija.Rows[0]["BrojPartije"]);
                klijentid = Conversions.ToString(dtPartija.Rows[0]["KlijentID"]);
                dtFajlovi.Columns.Add("Ime fajla");
                dtFajlovi.Columns.Add("Path");
                dtFajlovi.Columns.Add("Datum");
                if (!Directory.Exists(MyPath + @"\\upload_fajlovi\\" + klijentid))
                {
                    Directory.CreateDirectory(MyPath + @"\\upload_fajlovi\\" + klijentid);
                }

                foreach (var fajl in new DirectoryInfo(MyPath + @"\\upload_fajlovi\\" + klijentid).GetFiles("*" + brojpartije + "*"))
                {
                    string brojpartijefajl = "";
                    try
                    {
                        brojpartijefajl = Conversions.ToLong(Regex.Matches(fajl.Name, "[0-9]*")[0].Value).ToString();
                    }
                    catch
                    {
                    }

                    if ((brojpartijefajl ?? "") == (brojpartije ?? ""))
                    {
                        dtFajlovi.Rows.Add(fajl.Name, "upload_fajlovi/" + klijentid + "/" + fajl.Name, fajl.LastWriteTime);
                    }
                }
                dtFajlovi.DefaultView.Sort = "Datum";
                GridView17.DataSource = dtFajlovi;
                GridView17.DataBind();
            }


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SqlDataSource4.Insert();
            GridView7.PageIndex = GridView7.PageCount;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            SqlDataSource5.Insert();
            GridView9.PageIndex = GridView9.PageCount;
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            // SqlDataSource6.Insert()
            SqlDataSource6.Insert();
            GridView11.PageIndex = GridView11.PageCount;
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            SqlDataSource8.Insert();
            GridView6.DataBind();
        }

        protected void Menu1_MenuItemClick(object sender, MenuEventArgs e)
        {
            MultiView1.ActiveViewIndex = Conversions.ToInteger(Menu1.SelectedItem.Value);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            Response.Redirect("reports/Troskovnik.aspx?PartijaID=" + Request.QueryString["ID"] + "&TroskovnikID=1");
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            Response.Redirect("reports/Troskovnik.aspx?PartijaID=" + Request.QueryString["ID"] + "&TroskovnikID=2");
        }

        private void ObradiGreske(ref object sender, ref EventArgs e)
        {
            string msg = "Message from server side";
            if (e is DetailsViewUpdatedEventArgs)
            {
                DetailsViewUpdatedEventArgs ve;
                ve = (DetailsViewUpdatedEventArgs)e;
                if (!Information.IsNothing(ve.Exception))
                {
                    if (ve.Exception.Message.Contains("was not recognized as a valid DateTime"))
                    {
                        msg = "Unijeli ste datum nepravilnog formata. " + Constants.vbNewLine + "Datum mora biti formata dd.mm.gggg ili gggg-mm-dd" + Constants.vbNewLine + "Ispravite unesene podatke, ili odustanite od izmjene." + Constants.vbNewLine + ve.Exception.Message;
                    }
                    else if (ve.Exception.Message.Contains("was not in a correct format."))
                    {
                        msg = "Unijeli ste podatak nepravilnog formata. " + Constants.vbNewLine + "Ispravite unesene podatke, ili odustanite od izmjene.";
                    }
                    else
                    {
                        msg = "Došlo je do greške prilikom ažuriranja podataka." + Constants.vbNewLine + ve.Exception.Message + Constants.vbNewLine + "Ispravite unesene podatke, ili odustanite od izmjene.";
                    }

                    lblError.Text = msg;
                    lblError.Visible = true;
                    ve.KeepInEditMode = true;
                    ve.ExceptionHandled = true;
                }
                else
                {
                    lblError.Text = "";
                    lblError.Visible = false;
                }
            }
            else if (e is GridViewUpdatedEventArgs)
            {
                GridViewUpdatedEventArgs ve;
                ve = (GridViewUpdatedEventArgs)e;
                if (!Information.IsNothing(ve.Exception))
                {
                    if (ve.Exception.Message.Contains("was not recognized as a valid DateTime"))
                    {
                        msg = "Unijeli ste datum nepravilnog formata. " + Constants.vbNewLine + "Datum mora biti formata dd.mm.gggg ili gggg-mm-dd" + Constants.vbNewLine + "Ispravite unesene podatke, ili odustanite od izmjene.";
                    }
                    else if (ve.Exception.Message.Contains("was not in a correct format."))
                    {
                        msg = "Unijeli ste podatak nepravilnog formata. " + Constants.vbNewLine + "Ispravite unesene podatke, ili odustanite od izmjene.";
                    }
                    else
                    {
                        msg = "Došlo je do greške prilikom ažuriranja podataka." + Constants.vbNewLine + ve.Exception.Message + Constants.vbNewLine + "Ispravite unesene podatke, ili odustanite od izmjene.";
                    }

                    lblError.Text = msg;
                    lblError.Visible = true;
                    ve.KeepInEditMode = true;
                    ve.ExceptionHandled = true;
                }
                else
                {
                    lblError.Text = "";
                    lblError.Visible = false;
                }
            }
            else
            {
                lblError.Text = "";
                lblError.Visible = false;
                return;
            }
        }

        protected void GridView7_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView7_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView9_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView9_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView11_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView11_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView6_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView6_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void cmdStampajTemplejt_Click(object sender, EventArgs e)
        {
            StreamReader myStreamReaderL1;
            // Dim myStream As System.IO.StreamWriter

            string myStr;
            string MyPath;
            string OutputFileName;
            Dictionary<string, string> partials = new Dictionary<string, string>();
            MyPath = Microsoft.VisualBasic.FileIO.FileSystem.GetParentPath(Server.MapPath(Request.ServerVariables["PATH_INFO"]));
            myStreamReaderL1 = File.OpenText(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(MyPath + @"\print_templates\", Session["KlijentID"]), @"\"), cmbTemplate.SelectedItem.Text)));
            myStr = myStreamReaderL1.ReadToEnd();
            myStreamReaderL1.Close();

            var partialsDir = new DirectoryInfo(MyPath + @"\print_templates\partial");
            var files = partialsDir.GetFiles();

            foreach (var file in partialsDir.GetFiles())
            {
                var partialStreamReader = File.OpenText(file.FullName);
                var partialText = partialStreamReader.ReadToEnd();
                partials.Add(file.Name.Split('.')[0], partialText);
            }

            System.Data.SqlClient.SqlDataReader PartijaDataReader;
            System.Data.SqlClient.SqlDataReader NaplataDataReader;
            PartijaDataReader = (System.Data.SqlClient.SqlDataReader)SqlDataSource20.Select(DataSourceSelectArguments.Empty);
            NaplataDataReader = (System.Data.SqlClient.SqlDataReader)SqlDataSource22.Select(DataSourceSelectArguments.Empty);
            if (PartijaDataReader.HasRows)
            {
                string i_iv_br;
                PartijaDataReader.Read();
                if (string.IsNullOrEmpty(Conversions.ToString(PartijaDataReader["ResenjeBroj"])))
                {
                    i_iv_br = Conversions.ToString(PartijaDataReader["IVb"]);
                }
                else
                {
                    i_iv_br = Conversions.ToString(PartijaDataReader["ResenjeBroj"]);
                }

                string AdvTarifaBezPdv;
                string AdvTarifaPdv;
                string AdvTarifaSaPdv;

                // If (PartijaDataReader("DodajPDVNaAdvTarifu") = 1) Then
                // AdvTarifaBezPdv = PartijaDataReader("AdvTarifa")
                // AdvTarifaPdv = String.Format("0.00", CDbl(PartijaDataReader("IznosDuga")) * CDbl(PartijaDataReader("PDVStopa")))
                // AdvTarifaSaPdv = String.Format("0.00", CDbl(PartijaDataReader("IznosDuga")) * (1 + CDbl(PartijaDataReader("PDVStopa"))))
                // Else
                AdvTarifaBezPdv = Conversions.ToString(PartijaDataReader["AdvTarifaBezPdv"]);
                AdvTarifaPdv = Conversions.ToString(PartijaDataReader["AdvTarifaPdv"]);
                AdvTarifaSaPdv = Conversions.ToString(PartijaDataReader["AdvTarifaSaPdv"]);

                // End If

                myStr = myStr.Replace("##odlaganje_do##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["OdlaganjeDo"])));
                myStr = myStr.Replace("##i_iv_br##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["I_Iv_br"])));
                myStr = myStr.Replace("##broj_partije##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["BrojPartije"])));
                myStr = myStr.Replace("##resenje_broj##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["ResenjeBroj"])));
                myStr = myStr.Replace("##dug_od##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["DugOd"])));
                myStr = myStr.Replace("##dug_do##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["DugDo"])));
                myStr = myStr.Replace("##iznos_duga##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["IznosDuga"])));
                myStr = myStr.Replace("##adv_tarifa_bez_pdv##", GetRtfUnicodeEscapedString(AdvTarifaBezPdv));
                myStr = myStr.Replace("##adv_tarifa_pdv##", GetRtfUnicodeEscapedString(AdvTarifaPdv));
                myStr = myStr.Replace("##adv_tarifa##", GetRtfUnicodeEscapedString(AdvTarifaSaPdv));
                myStr = myStr.Replace("##sudske_takse##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["SudskeTakse"])));
                myStr = myStr.Replace("##trenutni_dug##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["TrenutniDug"])));
                myStr = myStr.Replace("##platio_iznos##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["PlatioIznos"])));
                myStr = myStr.Replace("##predato_dana##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["PredatoDana"])));
                myStr = myStr.Replace("##doneto_dana##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["DonetoDana"])));
                myStr = myStr.Replace("##primio_dana##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["PrimioDana"])));
                myStr = myStr.Replace("##napomena_napomena##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Napomena"])));
                myStr = myStr.Replace("##spojen_uibroj##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["SpojenUIBroj"])));
                myStr = myStr.Replace("##ivb##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["IVb"])));
                myStr = myStr.Replace("##pb##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Pb"])));
                myStr = myStr.Replace("##duznik_ime##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Ime"])));
                myStr = myStr.Replace("##ukupan_dug##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["UkupanDug"])));
                myStr = myStr.Replace("##dug_adv##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["DugAdv"])));
                myStr = myStr.Replace("##dug_pov##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["DugPov"])));
                myStr = myStr.Replace("##sud_naziv##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["SudNaziv"])));
                myStr = myStr.Replace("##jmbg##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["JMBG"])));
                myStr = myStr.Replace("##reg_br##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["RegBr"])));
                myStr = myStr.Replace("##duznik_adresa##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Adresa"])));
                myStr = myStr.Replace("##duznik_mjesto##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Mjesto"])));
                myStr = myStr.Replace("##duznik_prebivaliste##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Prebivaliste"])));
                myStr = myStr.Replace("##jmbg_reg_br##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["JMBGRegBr"])));
                myStr = myStr.Replace("##povjerilac##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["KlijentNaziv"])));
                myStr = myStr.Replace("##racun_povjerioca##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Racun"])));
                myStr = myStr.Replace("##zaveden_kod_pov##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["ZavedenKodPov"])));
                myStr = myStr.Replace("##osnovni_dug##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["OsnovniDug"])));
                myStr = myStr.Replace("##adv_tarifa_predlog##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["AdvTarifaPredlog"])));
                myStr = myStr.Replace("##sudske_takse##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["SudskeTakse"])));
                myStr = myStr.Replace("##licni_broj##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["LicniBroj"])));
                myStr = myStr.Replace("##nekretnina##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Nekretnina"])));
                myStr = myStr.Replace("##preduzece_naziv##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["PreduzeceNaziv"])));
                myStr = myStr.Replace("##preduzece_adresa##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["PreduzeceAdresa"])));
                myStr = myStr.Replace("##preduzece_pib##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["PreduzecePIB"])));
                myStr = myStr.Replace("##dokaz##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Dokaz"])));
                myStr = myStr.Replace("##pozvati_se_na##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["PozvatiSeNa"])));
                myStr = myStr.Replace("##vozila##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["Vozila"])));
                myStr = myStr.Replace("##datum##", GetRtfUnicodeEscapedString(Strings.Format(DateAndTime.Now.ToLocalTime(), "dd.MM.yyyy.")));
                myStr = myStr.Replace("##clanovi_domacinstva##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["ClanoviDomacinstva"])));
                myStr = myStr.Replace("##spisak_firmi##", GetRtfUnicodeEscapedString(Conversions.ToString(PartijaDataReader["SpisakFirmi"])));
                string NaplataBanka;
                string NaplataBlagajne;
                string NaplataVlasnistvo;
                string NaplataPojedinacno;
                string Naplata;
                string NaplataSamoNekretnina;
                string newline = @"}{\rtlch\fcs1 \af0\afs20 \ltrch\fcs0 \f37\fs20\insrsid11028091\par }{\rtlch\fcs1 \af0\afs20 \ltrch\fcs0 \f37\fs20\insrsid6037075\charrsid11028091 ";
                Naplata = "";
                NaplataBanka = "";
                NaplataBlagajne = "";
                NaplataVlasnistvo = "";
                NaplataSamoNekretnina = "";
                if (NaplataDataReader.HasRows)
                {
                    int index_preduzece;
                    int index_licnibroj;
                    int index_nekretnina;
                    int index_vozilo;
                    index_preduzece = NaplataDataReader.GetOrdinal("Preduzece");
                    index_licnibroj = NaplataDataReader.GetOrdinal("LicniBroj");
                    index_nekretnina = NaplataDataReader.GetOrdinal("Nekretnina");
                    index_vozilo = NaplataDataReader.GetOrdinal("Vozila");
                    while (NaplataDataReader.Read())
                    {
                        if (!NaplataDataReader.IsDBNull(index_preduzece))
                        {
                            if (!string.IsNullOrEmpty(Conversions.ToString(NaplataDataReader["Preduzece"])))
                            {
                                NaplataPojedinacno = partials["NaplataFirma"];
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", Conversions.ToString(NaplataDataReader["Ime"]));
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##firma_pojedinacno##", Conversions.ToString(NaplataDataReader["Preduzece"]));
                                if (!string.IsNullOrEmpty(NaplataBlagajne))
                                    NaplataBlagajne = NaplataBlagajne + newline;
                                NaplataBlagajne = NaplataBlagajne + NaplataPojedinacno;
                            }
                        }

                        if (!NaplataDataReader.IsDBNull(index_licnibroj))
                        {
                            if (!string.IsNullOrEmpty(Conversions.ToString(NaplataDataReader["LicniBroj"])))
                            {
                                NaplataPojedinacno = partials[".NaplataPenzija"];
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", Conversions.ToString(NaplataDataReader["Ime"]));
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##licni_broj_pojedinacno##", Conversions.ToString(NaplataDataReader["LicniBroj"]));
                                if (!string.IsNullOrEmpty(NaplataBlagajne))
                                    NaplataBlagajne = NaplataBlagajne + newline;
                                NaplataBlagajne = NaplataBlagajne + NaplataPojedinacno;
                            }
                        }

                        if (!NaplataDataReader.IsDBNull(index_nekretnina))
                        {
                            if (!string.IsNullOrEmpty(Conversions.ToString(NaplataDataReader["Nekretnina"])))
                            {
                                NaplataPojedinacno = partials["NaplataNekretnina"];
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", Conversions.ToString(NaplataDataReader["Ime"]));
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##nekretnina_pojedinacno##", Conversions.ToString(NaplataDataReader["Nekretnina"]));
                                if (!string.IsNullOrEmpty(NaplataVlasnistvo))
                                    NaplataVlasnistvo = NaplataVlasnistvo + newline;
                                NaplataVlasnistvo = NaplataVlasnistvo + NaplataPojedinacno;
                            }
                        }

                        if (!NaplataDataReader.IsDBNull(index_nekretnina))
                        {
                            if (!string.IsNullOrEmpty(Conversions.ToString(NaplataDataReader["Nekretnina"])))
                            {
                                if (string.IsNullOrEmpty(NaplataSamoNekretnina))
                                {
                                    NaplataPojedinacno = partials["NaplataSamoNekretnina"];
                                }
                                else
                                {
                                    NaplataPojedinacno = partials["NaplataNekretnina"];
                                }

                                NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", Conversions.ToString(NaplataDataReader["Ime"]));
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##nekretnina_pojedinacno##", Conversions.ToString(NaplataDataReader["Nekretnina"]));
                                if (!string.IsNullOrEmpty(NaplataSamoNekretnina))
                                    NaplataSamoNekretnina = NaplataSamoNekretnina + newline;
                                NaplataSamoNekretnina = NaplataSamoNekretnina + NaplataPojedinacno;
                            }
                        }

                        if (!NaplataDataReader.IsDBNull(index_vozilo))
                        {
                            if (!string.IsNullOrEmpty(Conversions.ToString(NaplataDataReader["Vozila"])))
                            {
                                NaplataPojedinacno = partials["NaplataVozilo"];
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##duznik_pojedinacno##", Conversions.ToString(NaplataDataReader["Ime"]));
                                NaplataPojedinacno = NaplataPojedinacno.Replace("##vozilo_pojedinacno##", Conversions.ToString(NaplataDataReader["Vozila"]));
                                if (!string.IsNullOrEmpty(NaplataVlasnistvo))
                                    NaplataVlasnistvo = NaplataVlasnistvo + newline;
                                NaplataVlasnistvo = NaplataVlasnistvo + NaplataPojedinacno;
                            }
                        }
                    }
                }

                // If (NaplataBlagajne <> "") Then NaplataBlagajne = NaplataBlagajne + newline + My.Settings.NaplataZabranjuje
                if (!string.IsNullOrEmpty(NaplataBlagajne) & !string.IsNullOrEmpty(NaplataVlasnistvo))
                    NaplataBlagajne = NaplataBlagajne + newline;
                Naplata = NaplataBlagajne; // + NaplataVlasnistvo
                if (string.IsNullOrEmpty(Naplata))
                {
                    Naplata = partials["NaplataBanka"];
                }
                else if (!string.IsNullOrEmpty(Naplata))
                    Naplata = newline + Naplata + newline + partials["NaplataZabranjuje"];
                myStr = myStr.Replace("##naplata_banka##", GetRtfUnicodeEscapedString(NaplataBanka));
                myStr = myStr.Replace("##naplata##", GetRtfUnicodeEscapedString(Naplata));
                myStr = myStr.Replace("##naplata_blagajne##", GetRtfUnicodeEscapedString(NaplataBlagajne));
                myStr = myStr.Replace("##naplata_vlasnistvo##", GetRtfUnicodeEscapedString(NaplataVlasnistvo));
                myStr = myStr.Replace("##naplata_samo_nekretnina##", GetRtfUnicodeEscapedString(NaplataSamoNekretnina));
                NaplataDataReader.Close();
                string strIme;
                strIme = Strings.Replace(Strings.Replace(Strings.Replace(Conversions.ToString(Operators.ConcatenateObject(PartijaDataReader["Ime"], ".rtf")), "\"", ""), ",", ""), ";", "");
                foreach (var c in Path.GetInvalidFileNameChars())
                    strIme = strIme.Replace(Conversions.ToString(c), "");
                OutputFileName = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Za štampu - ", PartijaDataReader["BrojPartije"]), " "), strIme));
                PartijaDataReader.Close();

                // Save myStr
                // myStream = System.IO.File.CreateText("C:\FileOut.txt")
                // myStream.WriteLine(myStr)
                // myStream.Close()

                Response.Clear();
                Response.ContentType = "application/rtf";
                Response.AddHeader("content-disposition", "filename=" + OutputFileName);

                // // write string data to Response.OutputStream here
                Response.Write(myStr);
                //HttpContext.Current.Response.End();
            }
        }

        public string GetRtfUnicodeEscapedString(string s)
        {
            var enumerator = StringInfo.GetTextElementEnumerator(s);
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

        protected void cmdStampajTemplejt0_Click(object sender, EventArgs e)
        {
            System.Data.SqlClient.SqlDataReader PartijaDataReader;
            bool Penzioner;
            bool Zaposlen;
            bool ImaNekretninu;
            bool PravnoLice;
            bool ImaVozilo;
            string DefaultTemplateName;
            PartijaDataReader = (System.Data.SqlClient.SqlDataReader)SqlDataSource20.Select(DataSourceSelectArguments.Empty);
            if (PartijaDataReader.HasRows)
            {
                PartijaDataReader.Read();
                if (string.IsNullOrEmpty(Conversions.ToString(PartijaDataReader["Vozila"])))
                {
                    ImaVozilo = false;
                }
                else
                {
                    ImaVozilo = true;
                }

                if (string.IsNullOrEmpty(Conversions.ToString(PartijaDataReader["LicniBroj"])))
                {
                    Penzioner = false;
                }
                else
                {
                    Penzioner = true;
                }

                if (string.IsNullOrEmpty(Conversions.ToString(PartijaDataReader["Nekretnina"])))
                {
                    ImaNekretninu = false;
                }
                else
                {
                    ImaNekretninu = true;
                }

                if (string.IsNullOrEmpty(Conversions.ToString(PartijaDataReader["SpisakFirmi"])))
                {
                    Zaposlen = false;
                }
                else
                {
                    Zaposlen = true;
                }

                if (string.IsNullOrEmpty(Conversions.ToString(PartijaDataReader["RegBr"])))
                {
                    PravnoLice = false;
                }
                else
                {
                    PravnoLice = true;
                }

                if (PravnoLice)
                {
                    if (ImaVozilo)
                    {
                        DefaultTemplateName = "Predlog za izvrsenje pravna lica sa vozilom.rtf";
                    }
                    else
                    {
                        DefaultTemplateName = "Predlog za izvrsenje pravna lica bez vozila.rtf";
                    }
                }
                else
                {
                    DefaultTemplateName = "Predlog za izvrsenje fizicka lica.rtf";
                    // If ImaNekretninu Then
                    // If Zaposlen Then
                    // If ImaVozilo Then
                    // DefaultTemplateName = "Predlog za izvrsenje zaposleni-sa nekretninom sa vozilom.rtf"
                    // Else
                    // DefaultTemplateName = "Predlog za izvrsenje zaposleni-sa nekretninom bez vozila.rtf"
                    // End If

                    // ElseIf Penzioner Then
                    // If ImaVozilo Then
                    // DefaultTemplateName = "Predlog za izvrsenje penzioneri-sa nekretninom sa vozilom.rtf"
                    // Else
                    // DefaultTemplateName = "Predlog za izvrsenje penzioneri-sa nekretninom bez vozila.rtf"
                    // End If

                    // Else
                    // If ImaVozilo Then
                    // DefaultTemplateName = "Predlog za izvrsenje nezaposleni i nepenzioneri-sa nekretninom sa vozilom.rtf"
                    // Else
                    // DefaultTemplateName = "Predlog za izvrsenje nezaposleni i nepenzioneri-sa nekretninom bez vozila.rtf"
                    // End If

                    // End If
                    // Else
                    // If Zaposlen Then
                    // If ImaVozilo Then
                    // DefaultTemplateName = "Predlog za izvrsenje zaposleni-bez nekretnine sa vozilom.rtf"
                    // Else
                    // DefaultTemplateName = "Predlog za izvrsenje zaposleni-bez nekretnine bez vozila.rtf"
                    // End If

                    // ElseIf Penzioner Then
                    // If ImaVozilo Then
                    // DefaultTemplateName = "Predlog za izvrsenje penzioneri-bez nekretnine sa vozilom.rtf"
                    // Else
                    // DefaultTemplateName = "Predlog za izvrsenje penzioneri-bez nekretnine bez vozila.rtf"
                    // End If

                    // Else
                    // If ImaVozilo Then
                    // DefaultTemplateName = "Predlog za izvrsenje nezaposleni i nepenzioneri-bez nekretnine sa vozilom.rtf"
                    // Else
                    // DefaultTemplateName = "Predlog za izvrsenje nezaposleni i nepenzioneri-bez nekretnine bez vozila.rtf"
                    // End If

                    // End If
                    // End If

                }

                cmbTemplate.SelectedIndex = cmbTemplate.Items.IndexOf(cmbTemplate.Items.FindByText(DefaultTemplateName));
            }
        }

        protected void FormView2_PageIndexChanging(object sender, FormViewPageEventArgs e)
        {
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            SqlDataReader novaPartijaDataReader;
            novaPartijaDataReader = (SqlDataReader)SqlDataSource23.Select(DataSourceSelectArguments.Empty);

            if (novaPartijaDataReader.HasRows)
            {
                novaPartijaDataReader.Read();
                if (!string.IsNullOrEmpty(Conversions.ToString(novaPartijaDataReader["NovaPartijaID"])))
                {
                    string novaPartijaID = Conversions.ToString(novaPartijaDataReader["NovaPartijaID"]);
                    Response.Redirect($"Partija.aspx?ID={novaPartijaID}");
                }
            }
        }
    }
}