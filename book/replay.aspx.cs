using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;

namespace book

{
    public partial class replay : System.Web.UI.Page
    {
        connection obj = new connection();
        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "select admin_email from admin_table where admin_id=" + Session["uid"] + "";
            SqlDataReader dr = obj.Fn_Reader(s);
            while (dr.Read())
            {
                txtFrom.Text = dr["admin_email"].ToString();
            }
            string z = "SELECT dbo.ureg_tab.email FROM dbo.ureg_tab INNER JOIN dbo.FEEDBACK ON dbo.ureg_tab.user_id = dbo.FEEDBACK.user_id where dbo.FEEDBACK.user_id= " + Session["Fid"] + "";
            SqlDataReader dr1 = obj.Fn_Reader(z);
            while (dr1.Read())
            {
                txtTo.Text = dr1["email"].ToString();
            }

        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string s = "select admin_name from admin_table where admin_id=" + Session["uid"] + "";
            string cv = obj.Fn_Scalar(s);
            string z = "SELECT dbo.ureg_tab.name FROM dbo.ureg_tab INNER JOIN dbo.FEEDBACK ON dbo.ureg_tab.user_id = dbo.FEEDBACK.user_id where dbo.FEEDBACK.user_id=" + Session["Fid"] + "";
            string gh = obj.Fn_Scalar(z);

            SendEmail2(cv, txtFrom.Text, "leec lifa ddtf ixpw", gh, txtTo.Text, txtSubject.Text, txtBody.Text);

        }
        public static void SendEmail2(string yourname, string yourGmailUserName, string yourGmailPassword, string tonaame, string toEmail, string subject, string body)

        {
            string to = toEmail; //To address    
            string from = yourGmailUserName; //From address    
            MailMessage message = new MailMessage(from, to);

            string mailbody = body;
            message.Subject = subject;
            message.Body = mailbody;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
            System.Net.NetworkCredential basicCredential1 = new
            System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
            client.EnableSsl = true;
            client.UseDefaultCredentials = true;
            client.Credentials = basicCredential1;
            try
            {
                client.Send(message);
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}