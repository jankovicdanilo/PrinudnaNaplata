using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Import : Page
    {
        public Import()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.OrObject(Operators.ConditionalCompareObjectEqual(Session["KlijentID"], 0, false), Information.IsNothing(Session["KlijentID"]))))
            {
                Label1.Text = "Za excel import neophodno je odabrati klijenta!";
                // Response.Redirect("ExcelImport.aspx")
                return;
                // Response.Redirect("ExcelImport.aspx")
                return;
            }

            string fajl;
            fajl = MapPath("fajlovi/" + Request.QueryString["ID"]);
            if (!System.IO.File.Exists(fajl))
            {
                Label1.Text = "Izabrani fajl ne postoji!";
                return;
            }

            if (!Information.IsNumeric(Request.QueryString["FileID"]))
            {
                Label1.Text = "Greška u zahtjevnom kodu!";
                return;
            }

            if (!((Request.QueryString["FileID"] ?? "") == (Strings.Left(Request.QueryString["ID"], Strings.Len(Request.QueryString["FileID"])) ?? "")))
            {
                Label1.Text = "Greška u zahtjevnom kodu!";
                return;
            }

            string sConnectionStringExcel = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fajl + ";Excel 12.0 Xml;HDR=YES";
            var objConnExcel = new OleDbConnection(sConnectionStringExcel);
            objConnExcel.Open();
            var objCmdSelectExcel = new OleDbCommand("SELECT ZavedenKodPov, Ime, Mjesto, Adresa, JMBG, RegBr, LicniBroj, ZaposlenKod, Nepoznat, Umro, Penzioner, Reon, VoziloProizvodjac, VoziloModel, VoziloRegistracija, Nekretnina, Datum, KontoBroj, NazivKonta, OpisPromjene, Dug, Pot FROM [Sheet1$]", objConnExcel);
            var objAdapterExcel = new OleDbDataAdapter();
            objAdapterExcel.SelectCommand = objCmdSelectExcel;
            var objDatasetExcel = new DataSet();
            try
            {
                objAdapterExcel.Fill(objDatasetExcel, "XLData");
            }
            catch (Exception ex)
            {
                Label1.Text = "Nepravilan format excel fajla! " + ex.Message;
                // Response.Redirect("ExcelImport.aspx")
                return;
            }

            DataTable tExcel;
            tExcel = objDatasetExcel.Tables[0];
            string sConnectionStringDB = "";
            Configuration rootWebConfig;
            rootWebConfig = System.Web.Configuration.WebConfigurationManager.OpenWebConfiguration("/PrinudnaNaplata");
            ConnectionStringSettings connString;
            if (rootWebConfig.ConnectionStrings.ConnectionStrings.Count > 0)
            {
                // MsgBox(rootWebConfig.ConnectionStrings.ConnectionStrings(1).ConnectionString)
                connString = rootWebConfig.ConnectionStrings.ConnectionStrings["partijeConnectionStringDuznici"];
                // MsgBox(connString)
                if (!Information.IsNothing(connString.ConnectionString))
                {
                    sConnectionStringDB = "Provider=SQLOLEDB;" + connString.ConnectionString;
                }
                else
                {
                    sConnectionStringDB = "";
                }
            }

            var objConnDB = new OleDbConnection(sConnectionStringDB);
            objConnDB.Open();
            var objCmdSelectDBDuznik = new OleDbCommand("SELECT ZavedenKodPov, Ime, Mjesto, Adresa, JMBG, RegBr, LicniBroj, ZaposlenKod, Nepoznat, Umro, Penzioner, Reon, VoziloProizvodjac, VoziloModel, VoziloRegistracija, Nekretnina FROM tmpImportDuznik");
            var objCmdInsertDBDuznik = new OleDbCommand("INSERT INTO tmpImportDuznik (ZavedenKodPov, Ime, Mjesto, Adresa, JMBG, RegBr, LicniBroj, ZaposlenKod, Nepoznat, Umro, Penzioner, Reon, VoziloProizvodjac, VoziloModel, VoziloRegistracija, Nekretnina) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)");
            var objCmdDeleteDBDuznik = new OleDbCommand("DELETE FROM tmpImportDuznik");
            var objAdapterDBDuznik = new OleDbDataAdapter();
            objAdapterDBDuznik.InsertCommand = objCmdInsertDBDuznik;
            objAdapterDBDuznik.SelectCommand = objCmdSelectDBDuznik;
            objAdapterDBDuznik.DeleteCommand = objCmdDeleteDBDuznik;
            objAdapterDBDuznik.InsertCommand.Connection = objConnDB;
            objAdapterDBDuznik.SelectCommand.Connection = objConnDB;
            objAdapterDBDuznik.DeleteCommand.Connection = objConnDB;
            objCmdDeleteDBDuznik.ExecuteNonQuery();
            objAdapterDBDuznik.InsertCommand.Parameters.Add("ZavedenKodPov", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["ZavedenKodPov"].SourceColumn = "ZavedenKodPov";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("Ime", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["Ime"].SourceColumn = "Ime";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("Mjesto", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["Mjesto"].SourceColumn = "Mjesto";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("Adresa", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["Adresa"].SourceColumn = "Adresa";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("JMBG", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["JMBG"].SourceColumn = "JMBG";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("RegBr", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["RegBr"].SourceColumn = "RegBr";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("LicniBroj", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["LicniBroj"].SourceColumn = "LicniBroj";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("ZaposlenKod", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["ZaposlenKod"].SourceColumn = "ZaposlenKod";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("Nepoznat", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["Nepoznat"].SourceColumn = "Nepoznat";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("Umro", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["Umro"].SourceColumn = "Umro";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("Penzioner", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["Penzioner"].SourceColumn = "Penzioner";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("Reon", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["Reon"].SourceColumn = "Reon";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("VoziloProizvodjac", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["VoziloProizvodjac"].SourceColumn = "VoziloProizvodjac";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("VoziloModel", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["VoziloModel"].SourceColumn = "VoziloModel";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("VoziloRegistracija", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["VoziloRegistracija"].SourceColumn = "VoziloRegistracija";
            objAdapterDBDuznik.InsertCommand.Parameters.Add("Nekretnina", OleDbType.VarWChar);
            objAdapterDBDuznik.InsertCommand.Parameters["Nekretnina"].SourceColumn = "Nekretnina";
            var objDatasetDBDuznik = new DataSet();
            objAdapterDBDuznik.Fill(objDatasetDBDuznik, "tmpImportDuznik");
            DataTable tDBDuznik;
            tDBDuznik = objDatasetDBDuznik.Tables[0];
            DataRow nRowDuznik;
            var objCmdSelectDBKartica = new OleDbCommand("SELECT ZavedenKodPov, Datum, KontoBroj, NazivKonta, OpisPromjene, Dug, Pot FROM tmpImportKartica");
            var objCmdInsertDBKartica = new OleDbCommand("INSERT INTO tmpImportKartica (ZavedenKodPov, Datum, KontoBroj, NazivKonta, OpisPromjene, Dug, Pot) VALUES (?, ?, ?, ?, ?, ?, ?)");
            var objCmdDeleteDBKartica = new OleDbCommand("DELETE FROM tmpImportKartica");
            var objAdapterDBKartica = new OleDbDataAdapter();
            objAdapterDBKartica.InsertCommand = objCmdInsertDBKartica;
            objAdapterDBKartica.SelectCommand = objCmdSelectDBKartica;
            objAdapterDBKartica.DeleteCommand = objCmdDeleteDBKartica;
            objAdapterDBKartica.InsertCommand.Connection = objConnDB;
            objAdapterDBKartica.SelectCommand.Connection = objConnDB;
            objAdapterDBKartica.DeleteCommand.Connection = objConnDB;
            objCmdDeleteDBKartica.ExecuteNonQuery();
            objAdapterDBKartica.InsertCommand.Parameters.Add("ZavedenKodPov", OleDbType.VarWChar);
            objAdapterDBKartica.InsertCommand.Parameters["ZavedenKodPov"].SourceColumn = "ZavedenKodPov";
            objAdapterDBKartica.InsertCommand.Parameters.Add("Datum", OleDbType.Date);
            objAdapterDBKartica.InsertCommand.Parameters["Datum"].SourceColumn = "Datum";
            objAdapterDBKartica.InsertCommand.Parameters.Add("KontoBroj", OleDbType.VarWChar);
            objAdapterDBKartica.InsertCommand.Parameters["KontoBroj"].SourceColumn = "KontoBroj";
            objAdapterDBKartica.InsertCommand.Parameters.Add("NazivKonta", OleDbType.VarWChar);
            objAdapterDBKartica.InsertCommand.Parameters["NazivKonta"].SourceColumn = "NazivKonta";
            objAdapterDBKartica.InsertCommand.Parameters.Add("OpisPromjene", OleDbType.VarWChar);
            objAdapterDBKartica.InsertCommand.Parameters["OpisPromjene"].SourceColumn = "OpisPromjene";
            objAdapterDBKartica.InsertCommand.Parameters.Add("Dug", OleDbType.Decimal);
            objAdapterDBKartica.InsertCommand.Parameters["Dug"].SourceColumn = "Dug";
            objAdapterDBKartica.InsertCommand.Parameters.Add("Pot", OleDbType.Decimal);
            objAdapterDBKartica.InsertCommand.Parameters["Pot"].SourceColumn = "Pot";
            var objDatasetDBKartica = new DataSet();
            objAdapterDBKartica.Fill(objDatasetDBKartica, "tmpImportKartica");
            DataTable tDBKartica;
            tDBKartica = objDatasetDBKartica.Tables[0];
            DataRow nRowKartica;
            int i;
            var loopTo = tExcel.Rows.Count - 1;
            for (i = 0; i <= loopTo; i++)
            {
                nRowDuznik = tDBDuznik.NewRow();
                nRowDuznik["ZavedenKodPov"] = tExcel.Rows[i]["ZavedenKodPov"];
                nRowDuznik["Ime"] = tExcel.Rows[i]["Ime"];
                nRowDuznik["Mjesto"] = tExcel.Rows[i]["Mjesto"];
                nRowDuznik["Adresa"] = tExcel.Rows[i]["Adresa"];
                nRowDuznik["JMBG"] = tExcel.Rows[i]["JMBG"];
                nRowDuznik["RegBr"] = tExcel.Rows[i]["RegBr"];
                nRowDuznik["LicniBroj"] = tExcel.Rows[i]["LicniBroj"];
                nRowDuznik["ZaposlenKod"] = tExcel.Rows[i]["ZaposlenKod"];
                nRowDuznik["Nepoznat"] = tExcel.Rows[i]["Nepoznat"];
                nRowDuznik["Umro"] = tExcel.Rows[i]["Umro"];
                nRowDuznik["Penzioner"] = tExcel.Rows[i]["Penzioner"];
                nRowDuznik["Reon"] = tExcel.Rows[i]["Reon"];
                nRowDuznik["VoziloProizvodjac"] = tExcel.Rows[i]["VoziloProizvodjac"];
                nRowDuznik["VoziloModel"] = tExcel.Rows[i]["VoziloModel"];
                nRowDuznik["VoziloRegistracija"] = tExcel.Rows[i]["VoziloRegistracija"];
                nRowDuznik["Nekretnina"] = tExcel.Rows[i]["Nekretnina"];
                tDBDuznik.Rows.Add(nRowDuznik);
                if (!Information.IsDBNull(tExcel.Rows[i]["ZavedenKodPov"]))
                {
                    nRowKartica = tDBKartica.NewRow();
                    nRowKartica["ZavedenKodPov"] = tExcel.Rows[i]["ZavedenKodPov"];
                    nRowKartica["Datum"] = tExcel.Rows[i]["Datum"];
                    nRowKartica["KontoBroj"] = tExcel.Rows[i]["KontoBroj"];
                    nRowKartica["NazivKonta"] = tExcel.Rows[i]["NazivKonta"];
                    nRowKartica["OpisPromjene"] = tExcel.Rows[i]["OpisPromjene"];
                    nRowKartica["Dug"] = tExcel.Rows[i]["Dug"];
                    nRowKartica["Pot"] = tExcel.Rows[i]["Pot"];
                    tDBKartica.Rows.Add(nRowKartica);
                }
            }

            objAdapterDBDuznik.Update(objDatasetDBDuznik.Tables[0]);
            objAdapterDBKartica.Update(objDatasetDBKartica.Tables[0]);
            var objCmdImport = new OleDbCommand("EXEC dbo.ExcelImport ?");
            objCmdImport.Parameters.Add("KlijentID", OleDbType.BigInt);
            objCmdImport.Parameters["KlijentID"].Value = Conversions.ToInteger(Session["KlijentID"].ToString());
            objCmdImport.Connection = objConnDB;
            objCmdImport.ExecuteNonQuery();
            var objCmdDeleteFileInfo = new OleDbCommand("DELETE FROM Fajlovi WHERE FileID = ?");
            objCmdDeleteFileInfo.Parameters.Add("FileID", OleDbType.BigInt);
            objCmdDeleteFileInfo.Parameters["FileID"].Value = Conversions.ToDouble(Request.QueryString["FileID"]);
            objCmdDeleteFileInfo.Connection = objConnDB;
            objCmdDeleteFileInfo.ExecuteNonQuery();
            objConnDB.Close();
            objConnExcel.Close();
            objConnExcel.Dispose();
            System.IO.File.Delete(fajl);
            Response.Redirect("Duznici.aspx");
        }
    }
}