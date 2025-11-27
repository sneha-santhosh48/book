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
    public partial class userhomeForm1 : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sel = "select * from category where categorystatus='Available'";
                DataTable dt = obj.Fn_Datatable(sel);
                DataList1.DataSource = dt;
                DataList1.DataBind();
            }

        }

      

        protected void ImageButton1_Command1(object sender, CommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["categoryid"] = getid;
            Response.Redirect("viewproducts.aspx");
        }
    }
}