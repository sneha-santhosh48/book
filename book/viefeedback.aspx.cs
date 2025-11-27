using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace book
{
    public partial class viefeedback : System.Web.UI.Page
    {
        
        connection obj = new connection();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                string f = @"
                    SELECT 
                        U.user_id, 
                        U.name, 
                        F.feedback, 
                        F.Id 
                    FROM 
                        dbo.ureg_tab AS U  
                    INNER JOIN 
                        dbo.FEEDBACK AS F ON U.user_id = F.user_id";

                try
                {
                    DataSet ds = obj.Fn_Adapter(f);
                    gridview1.DataSource = ds;
                    gridview1.DataBind();
                }
                catch (Exception ex)
                {
                    // If the GridView is still empty, this block will catch the error.
                    // Use a Label or Breakpoint to check the exact error message (ex.Message)
                    // if the query is still failing (e.g., if the user table is named something else).
                }
            }
        }

        protected void LinkButton1_Command1(object sender, CommandEventArgs e)
        {
            if (e.CommandArgument == null)
            {
                return;
            }

            
            Session["Fid"] = e.CommandArgument.ToString();

            Response.Redirect("replay.aspx");
        }
    }
}