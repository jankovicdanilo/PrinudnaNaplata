using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class NoviClanPorodice : Page
    {
        public NoviClanPorodice()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        private void DetailsView1_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("Duznik.aspx?ID=" + Request.QueryString["ID"]);
            }
        }

        private void DetailsView1_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
        {
            Response.Redirect("Duznik.aspx?ID=" + Request.QueryString["ID"]);
        }
    }
}