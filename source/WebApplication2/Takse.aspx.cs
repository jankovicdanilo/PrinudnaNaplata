using System;
using System.Web.UI;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Takse : Page
    {
        public Takse()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                GridView1.Columns[4].Visible = false;
                Button1.Enabled = false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SqlDataSource1.Insert();
        }
    }
}