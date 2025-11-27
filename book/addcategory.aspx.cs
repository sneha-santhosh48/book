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
    public partial class addcategory : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/phs/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string ins = "insert into category values('" + TextBox1.Text + "','" + p + "','Available','" + TextBox4.Text + "')";
            int i = obj.Fn_Nonquery(ins);
            if(i==1)
            {
                Label1.Text = "Category added";
            }
            else
            {
                Label1.Text = "unable to add";
            }
        }
    }
}