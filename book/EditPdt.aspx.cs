using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace book
{
    public partial class EditPdt : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                grid_view();
            }
        }
        public void grid_view()
        {
            string p = "select * from products_tab";
            DataSet ds = obj.Fn_Adapter(p);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            {
                GridView1.EditIndex = -1;
                grid_view();

            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            {
                GridView1.EditIndex = e.NewEditIndex;
                grid_view();
            }
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox textname = (TextBox)GridView1.Rows[i].Cells[1].Controls[0];
            TextBox textprice = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];

            TextBox textstatus = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox textdesc = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];
            FileUpload fileUpload = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
            HiddenField hiddenOldImage = (HiddenField)GridView1.Rows[i].FindControl("HiddenFieldOldImage");

            string imgPath = hiddenOldImage.Value; // Set old image as default

            if (fileUpload != null && fileUpload.HasFile)
            {


                string fileName = Path.GetFileName(fileUpload.FileName);
                string uploadPath = Server.MapPath("~/pic/") + fileName;
                fileUpload.SaveAs(uploadPath);
                imgPath = "~/pic/" + fileName;

            }

            string h = "update products_tab set status='" + textstatus.Text + "', name='" + textname.Text + "', price='" + textprice.Text + "' ,description='" + textdesc.Text + "', image='" + imgPath + "' where productid=" + getid + "";
            int c = obj.Fn_Nonquery(h);
            if (c == 1)
            {
                Label1.Text = "updated";

                GridView1.EditIndex = -1;
                grid_view();
            }
            else
            {
                Label1.Text = "error";
            }
        }
    }
}