using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace book
{
    public partial class product : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string sel="select categoryid,categoryname from category ";
                    DataSet ds = obj.Fn_Adapter(sel);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "categoryname";
                DropDownList1.DataValueField = "categoryid";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, "-select-");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string s= "~/pic/" + FileUpload1.FileName;
            
            FileUpload1.SaveAs(MapPath(s));
            string ins = "insert into products_tab values(" + DropDownList1.SelectedItem.Value + ",'" + TextBox1.Text + "','" + TextBox3.Text + "','" + TextBox2.Text + "','" + TextBox4.Text + "','" + s + "','" + TextBox5.Text + "','available')";

            int i = obj.Fn_Nonquery(ins);
            if(i==1)
            {
                Label1.Text = "product added";
            }
            else
            {
                Label1.Text = "unable to add";
            }
        }
    }
}