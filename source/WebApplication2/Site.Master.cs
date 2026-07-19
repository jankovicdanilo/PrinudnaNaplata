using System;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Site : MasterPage
    {
        public Site()
        {
            //this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Roles.IsUserInRole("Administratori") & !Roles.IsUserInRole("Korisnici"))
            {
                NavigationMenu.Items.RemoveAt(7);
                NavigationMenu.Items.RemoveAt(6);
                NavigationMenu.Items.RemoveAt(5);
                NavigationMenu.Items.RemoveAt(4);
                NavigationMenu.Items.RemoveAt(3);
                NavigationMenu.Items.RemoveAt(2);
                NavigationMenu.Items.RemoveAt(1);
                DropDownList1.Visible = false;
            }
            else if (Roles.IsUserInRole("Korisnici"))
            {
                // NavigationMenu.Items.RemoveAt(7)
                NavigationMenu.Items.RemoveAt(5);
                NavigationMenu.Items.RemoveAt(3);
                NavigationMenu.Items.RemoveAt(2);
            }

            if (Information.IsNothing(Session["UserName"]))
            {
                Session.Add("UserName", Page.User.Identity.Name);
            }

            Session["UserName"] = Page.User.Identity.Name;
            int DefaultKlijent;
            DataView dv;
            dv = (DataView)SqlDataSource2.Select(DataSourceSelectArguments.Empty);
            if (Information.IsNothing(dv))
            {
                DefaultKlijent = -1;
            }
            else if (dv.Count == 0)
            {
                DefaultKlijent = -1;
            }
            else
            {
                DefaultKlijent = Conversions.ToInteger(dv.Table.Rows[0][0]);
            }

            if (Information.IsNothing(Session["KlijentID"]) | !Information.IsNumeric(Session["KlijentID"]))
            {
                Session.Add("KlijentID", DefaultKlijent.ToString());
                Session["KlijentNaziv"] = "(svi klijenti)";
            }
            // MsgBox("SAD!" + Session.Item("KlijentID").ToString)
            if (IsPostBack)
            {
                Session["KlijentID"] = DropDownList1.SelectedValue;
                Session["KlijentNaziv"] = DropDownList1.SelectedItem?.Text ?? "(svi klijenti)";
            }
            else if (DefaultKlijent != -1)
            {
                    DropDownList1.SelectedValue = Session["KlijentID"].ToString();
                    //Session["KlijentNaziv"] = DropDownList1.SelectedItem.Text;
            }

            lblKlijent.Text = Session["KlijentNaziv"].ToString();

            dv = (DataView)SqlDataSource3.Select(DataSourceSelectArguments.Empty);
            int DozvoliIzmjene;
            DozvoliIzmjene = 0;
            if (Information.IsNothing(dv))
            {
                DozvoliIzmjene = 0;
            }
            else if (dv.Count == 0)
            {
                DozvoliIzmjene = 0;
            }
            else
            {
                DozvoliIzmjene = Conversions.ToInteger(dv.Table.Rows[0][0]);
            }

            if (Information.IsNothing(Session["DozvoliIzmjene"]))
            {
                Session.Add("DozvoliIzmjene", 0);
            }

            Session["DozvoliIzmjene"] = DozvoliIzmjene;
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void HeadLoginView_ViewChanged(object sender, EventArgs e)
        {
        }
    }
}