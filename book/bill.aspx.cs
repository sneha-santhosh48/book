using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace book
{
    public partial class bill : System.Web.UI.Page
    {
        // Assuming 'connection' class is defined elsewhere and handles database operations
        connection obj = new connection();

        protected void Page_Load(object sender, EventArgs e)
        {
            // --- 1. Session and Security Check ---
            // It is crucial to use parameters (e.g., SqlCommand.Parameters.AddWithValue) for
            // all database queries to prevent SQL Injection, especially when dealing with user input (like Session data).
            // For now, continuing with existing string concatenation pattern but strong caution is advised.

            if (Session["uid"] == null || Session["billid"] == null ||
                !int.TryParse(Session["uid"].ToString(), out int userId) ||
                !int.TryParse(Session["billid"].ToString(), out int billId))
            {
                // In a production environment, use lblStatus or a modal instead of Response.Write("<script>alert()</script>")
                // to handle errors gracefully.
                lblStatus.Text = "Error: Session data is missing or invalid. Please log in and try again.";
                return;
            }

            // Only load data on the initial page request, not on button clicks (postbacks)
            if (!IsPostBack)
            {
                // --- 2. Fetch Customer and Bill Details (Single Record) ---
                string f = "SELECT T1.name, T1.email, T1.phone, T1.address, T2.grandtotal " +
                           "FROM dbo.ureg_tab AS T1 " +
                           "INNER JOIN dbo.bill AS T2 ON T1.user_id = T2.user_id " +
                           "WHERE T2.user_id = " + userId + " AND T2.billid = " + billId;

                SqlDataReader dr = obj.Fn_Reader(f);

                if (dr.Read())
                {
                    lblCustomerName.Text = dr["name"].ToString();
                    lblCustomerAddress.Text = dr["address"].ToString();
                    lblCustomerphone.Text = dr["phone"].ToString();

                    // Format grand total to two decimal places
                    if (decimal.TryParse(dr["grandtotal"].ToString(), out decimal grandTotal))
                    {
                        lblGrandTotal.Text = grandTotal.ToString("N2");
                    }
                    else
                    {
                        lblGrandTotal.Text = dr["grandtotal"].ToString();
                    }

                    lblCustomerEmail.Text = dr["email"].ToString();

                    // Set the order date to the current date/time
                    lblOrderDate.Text = "Order Date: " + DateTime.Now.ToString("dd MMMM yyyy, h:mm tt");
                }
                else
                {
                    lblStatus.Text = "Error: Could not find customer or bill details.";
                }

                if (dr != null && !dr.IsClosed)
                {
                    dr.Close();
                }

                // --- 3. Fetch Order Items (Multiple Records) ---
                // NOTE: Using 'T2.name AS product_name' to match the DataField in the ASPX GridView
                string j = "SELECT T1.quantity, T1.subtotal, T2.name AS product_name, T2.price " +
                           "FROM dbo.order_tab AS T1 " +
                           "INNER JOIN dbo.products_tab AS T2 ON T1.productid = T2.productid " +
                           "WHERE T1.user_id = " + userId + " AND T1.status = 'order'";

                DataSet ds = obj.Fn_Adapter(j);
                gridview1.DataSource = ds;
                gridview1.DataBind();
            }
        }

        /// <summary>
        /// Handles the click event for the "Proceed to Payment" button.
        /// </summary>
        protected void btnPayNow_Click(object sender, EventArgs e)
        {
            // You would typically update the bill status here (e.g., status = 'pending_payment')
            // before redirecting to the external payment gateway.

            // Example of status update (requires obj.Fn_Nonquery to be accessible):
            /*
            if (Session["billid"] != null)
            {
                string updateQuery = "UPDATE dbo.bill SET status = 'Pending Payment' WHERE billid = " + Session["billid"].ToString();
                obj.Fn_Nonquery(updateQuery);
            }
            */

            // Redirect the user to the payment processing page
            Response.Redirect("payment.aspx");
        }
    }
}
