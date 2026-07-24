using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class ExcelImport : Page
    {
        public ExcelImport()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                Button1.Enabled = false;
                GridView1.Columns[2].Visible = false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                if (Strings.Right(FileUpload1.FileName, 4) == ".xls" | Strings.Right(FileUpload1.FileName, 5) == ".xlsx")
                {
                    SqlDataSource1.Insert();
                    GridView1.DataBind();
                }
                else
                {
                    Interaction.MsgBox("Validna ekstenzija excel fajla je .xls ili .xlsx! ");
                    return;
                }
            }
            else
            {
                Interaction.MsgBox("Niste izabrali fajl!");
                return;
            }
        }

        protected void SqlDataSource1_Inserted(object sender, SqlDataSourceStatusEventArgs e)
        {
            var command = e.Command;
            string id;
            string ext;
            ext = System.IO.Path.GetExtension(FileUpload1.FileName);
            id = Conversions.ToString(command.Parameters["@RETURN_VALUE"].Value);
            FileUpload1.SaveAs(Server.MapPath(@"~\fajlovi\" + id + ext));
        }
    }
}