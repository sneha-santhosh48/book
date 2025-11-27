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
    public partial class viewproducts : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                string p = "select * from products_tab where categoryid=" + Session["categoryid"] + " and status='available'";

                DataSet ds = obj.Fn_Adapter(p);
                DataList1.DataSource = ds;
                DataList1.DataBind();
            }

        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["productid"] = getid;
            Response.Redirect("viewoneproduct.aspx");

        }
    }
}