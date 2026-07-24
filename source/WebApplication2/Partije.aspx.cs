using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;
using Microsoft.VisualBasic.CompilerServices;

namespace WebApplication2
{
    public partial class Partije : Page
    {
        public Partije()
        {
            this.Load += Page_Load;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Session["DozvoliIzmjene"], 0, false)))
            {
                GridView1.Columns[7].Visible = false;
                Button3.Visible = false;
            }
            else
            {
                Button3.Visible = true;
                GridView1.Columns[7].Visible = true;
            }    
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            GridView1.DataBind();
            // If GridView1.Rows.Count = 1 Then
            // Dim JednaPartijaID As Long
            // Dim dv As DataView
            // dv = SqlDataSource4.Select(DataSourceSelectArguments.Empty)
            // JednaPartijaID = CLng(dv.Table.Rows(0)("PartijaID"))
            // Context.Response.Write("<script> language='javascript'>window.open('Partija.aspx?ID=" & JednaPartijaID & "','_newtab');</script>")

            // End If
        }

        protected void SqlDataSource4_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            XLWorkbook wb;
            DataTable dt;
            DataView view;
            MemoryStream ms;
            view = (DataView)SqlDataSource4.Select(DataSourceSelectArguments.Empty);
            dt = view.ToTable();
            DataTable dtc;
            dtc = dt.Clone();
            foreach (DataColumn tccolumn in dtc.Columns)
            {
                if (tccolumn.DataType == Type.GetType("System.Boolean"))
                {
                    tccolumn.DataType = Type.GetType("System.String");
                }
            }

            DataColumn tcolumn;
            foreach (DataRow trow in dt.Rows)
            {
                dtc.ImportRow(trow);
                DataRow newrow;
                newrow = dtc.Rows[dtc.Rows.Count - 1];
                int i;
                var loopTo = dt.Columns.Count - 1;
                for (i = 0; i <= loopTo; i++)
                {
                    if (dt.Columns[i].DataType == Type.GetType("System.Boolean"))
                    {
                        if (newrow[i].ToString().ToLower() == "true")
                        {
                            newrow[i] = dt.Columns[i].ColumnName.ToUpper();
                        }
                        else
                        {
                            newrow[i] = "";
                        }
                    }
                }
            }

            wb = new XLWorkbook();
            wb.Worksheets.Add(dtc);
            wb.RowHeight = 15d;
            foreach (var row in wb.Worksheet("DefaultView").Rows())
                row.Height = 15d;
            ms = new MemoryStream();
            wb.SaveAs(ms);
            string MyName;
            MyName = "Eksport" + " " + DateTime.Now.ToString() + ".xlsx";
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=" + MyName);
            Response.ContentType = "application/vnd.ms-excel";
            Response.BinaryWrite(ms.ToArray());
            Response.End();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect($"NoviDuznikPartija.aspx");
        }
    }
}