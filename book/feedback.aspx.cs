using System;
using System.Data.SqlClient; 
using System.Web.UI;

namespace book
{
    public partial class feedback : System.Web.UI.Page
    {
        
        connection obj = new connection();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Session["uid"] == null)
            {
                
                Label1.Text = "Error: User session expired or missing.";
                Label1.Visible = true;
                return;
            }

            
            string sql = "INSERT INTO dbo.FEEDBACK (user_id, feedback, reply, status) " +
                         "VALUES (@user_id, @feedback, @reply, @status)";

            
            int userId = Convert.ToInt32(Session["uid"]);

            
            string h = $"INSERT INTO FEEDBACK (user_id, feedback, reply, status) VALUES ({userId}, '{txtFeedback.Text.Replace("'", "''")}', 'nill', 1)";
            
            try
            {
                int i = obj.Fn_Nonquery(h); 

                if (i == 1)
                {
                    Label1.Text = "Thank you for your feedback!";
                    Label1.Visible = true;
                    txtFeedback.Text = string.Empty; 
                }
                else
                {
                    
                    Label1.Text = "Feedback submission failed. Please try again.";
                    Label1.Visible = true;
                }
            }
            catch (Exception ex)
            {
                
                Label1.Text = $"An error occurred: {ex.Message}";
                Label1.Visible = true;
            }
        }
    }
}