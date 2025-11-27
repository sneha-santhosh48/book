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
    public partial class login : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "select count(reg_id) from login_tab where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
            string cid = obj.Fn_Scalar(str);
            int cidd = Convert.ToInt32(cid);
            if (cidd == 1)
            {
                string str1 = "select reg_id from login_tab where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
                string regid = obj.Fn_Scalar(str1);
                Session["uid"] = regid;

                string str2 = "select log_type from login_tab where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
                string logtype = obj.Fn_Scalar(str2);
                if (logtype == "admin")
                {
                    Response.Redirect("adminhome.aspx");
                }
                else if (logtype == "user")
                {
                    Response.Redirect("userhomeForm1.aspx");
                }
            }
            else
            {
                Label1.Visible = true;
                Label1.Text = "Invalid";
            }
        }
    }
    
}