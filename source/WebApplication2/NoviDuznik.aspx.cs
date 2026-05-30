using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class NoviDuznik : Page
    {
        public NoviDuznik()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // DetailsView1.ChangeMode(DetailsViewMode.Insert)
        }

        private void DetailsView1_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("Duznici.aspx");
            }
        }

        private void DetailsView1_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
        {
            Response.Redirect("Duznici.aspx");
        }
    }
}