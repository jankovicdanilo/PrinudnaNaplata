using System;
using System.Web.UI;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Upload : Page
    {
        public Upload()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Session["UserFolder"] = GetUserFolderName(false);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private string GetUserFolderName(bool useSessionID)
        {

            // Dim sessionPath As String

            // If useSessionID Then
            // Dim ss As HttpSessionState = HttpContext.Current.Session
            // sessionPath = ss.SessionID
            // Else
            // sessionPath = DateAndTime.Now.ToString("yyyy_MM_dd-H_mm")
            // End If

            // Return sessionPath & "_" & System.Guid.NewGuid.ToString()

            return Conversions.ToString(Session["KlijentID"]);
        }
    }
}