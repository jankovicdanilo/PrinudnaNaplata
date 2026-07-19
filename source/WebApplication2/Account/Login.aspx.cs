using System;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Login : Page
    {
        public Login()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // RegisterHyperLink.NavigateUrl = "Register.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.QueryString("ReturnUrl"))
        }
    }
}