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
    public partial class userForm10 : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string w = "select state_id,state_name from state_table";
                DataSet ds = obj.Fn_Adapter(w);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "state_name";
                DropDownList1.DataValueField = "state_id";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, "-select-");
            }
            
        }
           

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select max(reg_id) from login_tab";
            string maxregid = obj.Fn_Scalar(sel);
            int regid = 0;
            if (maxregid == "")
            {
                regid = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                regid = newregid + 1;
            }

            string ins = "insert into ureg_tab values(" + regid + ",'" + DropDownList1.SelectedItem.Value + "','" + DropDownList2.SelectedItem.Value + "','" + TextBox1.Text + "'," + TextBox2.Text + ",'" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "','available')";
            int i = obj.Fn_Nonquery(ins);
            if (i == 1)
            {
                string inslogin = "insert into login_tab values(" + regid + ",'" + TextBox8.Text + "','" + TextBox9.Text + "','user')";
                int j = obj.Fn_Nonquery(inslogin);
                if (i == 1 && j == 1)
                {
                    Label1.Text = "Successfully Registered";
                }
                else
                {
                    Label1.Text = "Invalid Entry";
                }
            }
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string p = "select district_id,district_name from district_tab where state_id=" + DropDownList1.SelectedValue + "";
            DataSet ds = obj.Fn_Adapter(p);
            DropDownList2.DataSource = ds;
            DropDownList2.DataTextField ="district_name";
            DropDownList2.DataValueField ="district_id";
            DropDownList2.DataBind();
            DropDownList2.Items.Insert(0, "-select-");
        }
    }
}
