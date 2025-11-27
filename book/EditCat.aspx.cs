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
    public partial class EditCat : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                get_Grid();

        }
        public void get_Grid()
        {
            string s = "select * from category";
            DataSet ds = obj.Fn_Adapter(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            {
                GridView1.EditIndex = -1;
                get_Grid();

            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            {
                GridView1.EditIndex = e.NewEditIndex;
                get_Grid();
            }
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox textstatus = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox textdesc = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];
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

            string h = "update category set categorystatus='" + textstatus.Text + "', description='" + textdesc.Text + "',categoryimage='" + imgPath + "' where categoryid=" + getid + "";
            int c = obj.Fn_Nonquery(h);
            if (c == 1)
            {
                Label1.Text = "updated";

                GridView1.EditIndex = -1;
                get_Grid();
            }
            else
            {
                Label1.Text = "error";
            }
        }

       
    }
    
}