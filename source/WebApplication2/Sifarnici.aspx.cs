using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Sifarnici : Page
    {
        public Sifarnici()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                DetailsView1.Rows[2].Visible = false;
                GridView1.Columns[2].Visible = false;
                GridView2.Columns[3].Visible = false;
                GridView3.Columns[2].Visible = false;
                GridView4.Columns[3].Visible = false;
                Button1.Enabled = false;
                Button2.Enabled = false;
                Button3.Enabled = false;
            }

            string qsv;
            qsv = Request.QueryString["view"];
            if (!string.IsNullOrEmpty(qsv))
            {
                if (qsv == "sud")
                {
                    MultiView1.SetActiveView(ViewSud);
                }
                else if (qsv == "kontniplan")
                {
                    MultiView1.SetActiveView(ViewKontniPlan);
                }
                else if (qsv == "preduzece")
                {
                    MultiView1.SetActiveView(ViewPreduzece);
                }
                else if (qsv == "advtarifa")
                {
                    MultiView1.SetActiveView(ViewAdvTarifa);
                }
                else if (qsv == "podrazumijevanakonta")
                {
                    MultiView1.SetActiveView(ViewPodrazumijevanaKonta);
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("NoviSud.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            SqlDataSource2.Insert();
            GridView2.PageIndex = GridView2.PageCount;
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TextBox1.Text))
            {
                SqlDataSource4.Insert();
                GridView4.PageIndex = GridView4.PageCount;
            }
            else
            {
                Interaction.MsgBox("Morate unijeti novi jedinstveni broj konta!");
            }
        }

        protected void Menu1_MenuItemClick(object sender, MenuEventArgs e)
        {
            MultiView1.ActiveViewIndex = Conversions.ToInteger(Menu1.SelectedItem.Value);
        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TextBox1.Text))
            {
                Button3.Enabled = false;
            }
            else
            {
                Button3.Enabled = true;
            }
        }
    }
}