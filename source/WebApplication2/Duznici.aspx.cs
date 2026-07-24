using System;
using System.Web.UI;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Duznici : Page
    {
        public Duznici()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                // GridView1.Columns(3).Visible = False
                Button1.Enabled = false;
                Button1.Visible = false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("NoviDuznik.aspx");
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            GridView1.DataBind();
        }

        protected void PravnaFizicka_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}