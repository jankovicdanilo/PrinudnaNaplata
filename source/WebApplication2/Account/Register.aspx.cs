using System;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Register : Page
    {
        public Register()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // RegisterUser.ContinueDestinationPageUrl = Request.QueryString("ReturnUrl")
        }

        // Protected Sub RegisterUser_CreatedUser(ByVal sender As Object, ByVal e As EventArgs) Handles RegisterUser.CreatedUser
        // FormsAuthentication.SetAuthCookie(RegisterUser.UserName, False)
        // 
        // Dim continueUrl As String = RegisterUser.ContinueDestinationPageUrl
        // If String.IsNullOrEmpty(continueUrl) Then
        // continueUrl = "~/"
        // End If
        // 
        // Response.Redirect(continueUrl)
        // End Sub
    }
}