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
    public partial class viewoneproduct : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {
            string o = "select * from products_tab where productid=" + Session["productid"] + "";
            SqlDataReader dr = obj.Fn_Reader(o);
            if (dr.Read())
            {
                Image1.ImageUrl = dr["image"].ToString();
                Label1.Text = dr["name"].ToString();
                Label2.Text = dr["description"].ToString();
                Label3.Text = dr["price"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int qty;
            string p = TextBox1.Text;
            if (p == "")
            {
                qty = 0;
                TextBox1.Text = Convert.ToString(qty);
            }

            else
            {

                int newqty = Convert.ToInt32(TextBox1.Text);
                qty = newqty + 1;
                TextBox1.Text = Convert.ToString(qty);



            }



        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int qty;
            string p = TextBox1.Text;
            if (p == "")
            {
                qty = 0;
                TextBox1.Text = Convert.ToString(qty);
            }

            else
            {

                int newqty = Convert.ToInt32(TextBox1.Text);
                qty = newqty - 1;
                TextBox1.Text = Convert.ToString(qty);

            }

        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(TextBox1.Text);
            string a = "select price from products_tab where productid="+Session["productid"] + "";
            string p = obj.Fn_Scalar(a);
            int q = Convert.ToInt32(p);
            int subtotal = q * r;   
            string g = "insert into cart values("+Session["uid"]+"," +Session["productid"]+ "," +TextBox1.Text+ ", "+ subtotal +",1)";
            int ex = obj.Fn_Nonquery(g);
            if (ex == 1)
            {
                Label1.Visible = true;
                Label1.Text = "inserted";
            }

        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("addtocart.aspx");

        }

        
    }
}