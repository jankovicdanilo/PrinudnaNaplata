using System;
using System.Web.UI;

namespace WebApplication2
{
    public partial class WebForm1 : Page
    {
        public WebForm1()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        private void DetailsView1_ModeChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["PartijaID"]))
            {
                Response.Redirect("Partija.aspx?ID=" + Request.QueryString["PartijaID"] + "&view=edit");
            }
        }
    }
}