using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class NoviDuznikPartija : Page
    {
        public NoviDuznikPartija()
        {
            this.Load += NoviDuznikPartija_Load;
        }

        private void NoviDuznikPartija_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                Button8.Visible = false;
            }
            else
            {
                Button8.Visible = true;
            }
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

        protected void Button8_Click(object sender, EventArgs e)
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