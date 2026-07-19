using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Duznik : Page
    {
        public Duznik()
        {
            this.Load += Duznik_Load;
        }

        private void DetailsView1_ItemDeleted(object sender, DetailsViewDeletedEventArgs e)
        {
            Response.Redirect("Duznici.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            // Response.Redirect("NoviClanPorodice.aspx?ID=" & Request.QueryString("ID"))
            SqlDataSource2.Insert();
        }

        protected void DetailsView1_PageIndexChanging(object sender, DetailsViewPageEventArgs e)
        {
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("NovaPartija.aspx?DuznikID=" + Request.QueryString["ID"]);
        }

        protected void Menu1_MenuItemClick(object sender, MenuEventArgs e)
        {
            MultiView1.ActiveViewIndex = Conversions.ToInteger(Menu1.SelectedItem.Value);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            SqlDataSource4.Insert();
        }

        private void Duznik_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                DetailsView1.ChangeMode(DetailsViewMode.ReadOnly);
                DetailsView1.Rows[14].Visible = false;
                DetailsView2.Rows[5].Visible = false;
                GridView1.Columns[7].Visible = false;
                GridView3.Columns[6].Visible = false;
                GridView7.Columns[6].Visible = false;
                GridView8.Columns[6].Visible = false;
                // DetailsView2.Rows(10).Visible = False
                Button1.Enabled = false;
                Button2.Enabled = false;
                Button3.Enabled = false;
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

        protected void DetailsView1_ItemUpdated(object sender, DetailsViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void DetailsView1_ModeChanged(object sender, EventArgs e)
        {
            ObradiGreske(ref sender, ref e);
        }

        private void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView1_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        private void GridView3_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView3_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        private void GridView8_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void GridView8_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void DetailsView2_ItemUpdated(object sender, DetailsViewUpdatedEventArgs e)
        {
            EventArgs arge = e;
            ObradiGreske(ref sender, ref arge);
        }

        protected void DetailsView2_ModeChanged(object sender, EventArgs e)
        {
            ObradiGreske(ref sender, ref e);
        }
    }
}