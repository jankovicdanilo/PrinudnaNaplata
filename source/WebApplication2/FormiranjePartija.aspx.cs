using System;
using System.Web.UI;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class FormiranjePartija : Page
    {
        public FormiranjePartija()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["KlijentID"], 0, false)))
            {
                lbErrorKlijent.Visible = true;
                Button1.Enabled = false;
            }
            else
            {
                lbErrorKlijent.Visible = false;
                Button1.Enabled = true;
            }

            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                Button1.Enabled = false;
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (MultiView1.ActiveViewIndex == 0)
            {
                MultiView1.ActiveViewIndex = -1;
            }
            else
            {
                MultiView1.ActiveViewIndex = 0;
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (MultiView1.ActiveViewIndex == 1)
            {
                MultiView1.ActiveViewIndex = -1;
            }
            else
            {
                MultiView1.ActiveViewIndex = 1;
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            DatumOd.Text = Strings.Format(Calendar1.SelectedDate, "dd.MM.yyyy");
        }

        protected void Calendar2_SelectionChanged(object sender, EventArgs e)
        {
            DatumDo.Text = Strings.Format(Calendar2.SelectedDate, "dd.MM.yyyy");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                Interaction.MsgBox("Nemate pravo pristupa za formiranje partija!");
                return;
            }

            if (Information.IsDate(DatumOd.Text))
            {
                DatumOd.Text = Strings.Format(Conversions.ToDate(DatumOd.Text), "dd.MM.yyyy");
            }
            else
            {
                Interaction.MsgBox("Nepravilno unesen datum u polju 'datum od'!");
                return;
            }

            if (Information.IsDate(DatumDo.Text))
            {
                DatumDo.Text = Strings.Format(Conversions.ToDate(DatumDo.Text), "dd.MM.yyyy");
            }
            else
            {
                Interaction.MsgBox("Nepravilno unesen datum u polju 'datum do'!");
                return;
            }

            if (string.IsNullOrEmpty(DatumOd.Text))
            {
                Interaction.MsgBox("Morate popuniti početni datum!");
                return;
            }

            if (string.IsNullOrEmpty(DropDownList1.SelectedValue))
            {
                Interaction.MsgBox("Morate izabrati izvršni organ / sud!");
                return;
            }

            SqlDataSource9.Insert();
            Response.Redirect("Partije.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            DetailsView1.DataBind();
            GridView1.DataBind();
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["KlijentID"], 0, false)))
            {
                lbErrorKlijent.Visible = true;
                Button1.Enabled = false;
            }
            else
            {
                lbErrorKlijent.Visible = false;
                Button1.Enabled = true;
            }

            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                Button1.Enabled = false;
            }
        }
    }
}