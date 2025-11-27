
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Web.UI;



namespace book
{
    public partial class addtocart : System.Web.UI.Page
    {
        
        connection obj = new connection();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                if (Session["uid"] == null)
                {
                    Response.Redirect("login.aspx");
                    return;
                }
                grid_view();
                grand_total();
            }
        }

        
        public void grid_view()
        {
            
            string p = "SELECT dbo.products_tab.name, dbo.products_tab.image, dbo.products_tab.price, dbo.cart.cartid, dbo.cart.quantity, dbo.cart.subtotal FROM dbo.products_tab JOIN dbo.cart ON dbo.products_tab.productid = dbo.cart.productid where user_id=" + Session["uid"] + " and dbo.cart.status=1";

            DataSet ds = obj.Fn_Adapter(p);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        
        public void grand_total()
        {
            
            string p = "select sum(subtotal) from cart where user_id=" + Session["uid"] + " and status=1";
            string f = obj.Fn_Scalar(p);

            
            if (string.IsNullOrEmpty(f) || f == "0")
            {
                Label3.Text = "0";
                Label4.Text = "No products in cart";
            }
            else
            {
                Label3.Text = f;
                Label4.Text = "";
            }
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            grid_view();
        }

        
        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);

            
            string f = "UPDATE cart SET status=0 WHERE cartid=" + getid;

            obj.Fn_Nonquery(f);

            grid_view();
            grand_total();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            grid_view();
        }

        
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);

            
            TextBox textqty = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];

            if (!int.TryParse(textqty.Text, out int newQuantity) || newQuantity < 1)
            {
                
                GridView1.EditIndex = -1;
                grid_view();
                grand_total();
                return;
            }

            
            string updateQuery = $@"
                UPDATE dbo.cart
                SET 
                    quantity = {newQuantity},
                    subtotal = (
                        SELECT CAST(P.price AS INT) * {newQuantity} 
                        FROM dbo.products_tab P 
                        INNER JOIN dbo.cart C ON P.productid = C.productid 
                        WHERE C.cartid = {getid}
                    )
                WHERE cartid = {getid}";

            obj.Fn_Nonquery(updateQuery);

            GridView1.EditIndex = -1;
            grid_view();
            grand_total();
        }

      
        protected void Button1_Click(object sender, EventArgs e)
        {

           
            if (Session["uid"] == null) return;
            string userId = Session["uid"].ToString();

            
            string f = "select productid from cart where user_id=" + userId + " and status=1";
            SqlDataReader dr = obj.Fn_Reader(f);

            List<string> pdlist = new List<string>();
            while (dr.Read())
            {
                pdlist.Add((dr["productid"].ToString()));
            }
            dr.Close();

            foreach (string productid in pdlist)
            {
                
                string d = "select subtotal, quantity from cart where productid=" + productid + " and user_id=" + userId + " and status=1";
                SqlDataReader dv = obj.Fn_Reader(d);

                string subtotal = "0", qty = "0";
                if (dv.Read())
                {
                    subtotal = (dv["subtotal"].ToString());
                    qty = (dv["quantity"].ToString());
                }
                dv.Close();

               
                string w = "INSERT INTO dbo.order_tab VALUES(" + userId + "," + productid + "," + qty + "," + subtotal + ",'" + DateTime.Now.ToString("yyyy-MM-dd") + "','order')";
                obj.Fn_Nonquery(w);


                string k = "UPDATE cart SET status=0 WHERE productid=" + productid + " AND user_id=" + userId;
                obj.Fn_Nonquery(k);

                
                string b = "SELECT stock FROM products_tab WHERE productid=" + productid;
                string ni = obj.Fn_Scalar(b);

                int currentStock = Convert.ToInt32(ni);
                int orderedQty = Convert.ToInt32(qty);
                int updatedStock = currentStock - orderedQty;

                string up = "UPDATE products_tab SET stock=" + updatedStock + " WHERE productid=" + productid;
                obj.Fn_Nonquery(up);
            }

            
            string a = "SELECT SUM(subtotal) FROM order_tab WHERE user_id=" + userId + " AND status='order'";
            string l = obj.Fn_Scalar(a);

            
            string q = "INSERT INTO dbo.bill  VALUES(" + userId + "," + l + ",'"+ DateTime.Now.ToString("yyyy-MM-dd") + "')";
            int t = obj.Fn_Nonquery(q);

            
            string z = "SELECT MAX(billid) FROM dbo.bill WHERE user_id=" + userId;
            string h = obj.Fn_Scalar(z);

            if (!string.IsNullOrEmpty(h))
            {
                Session["billid"] = Convert.ToInt32(h);
            }

            if (t == 1)
            {
                grid_view();
                Response.Redirect("bill.aspx");
            }
            else
            {
                
                Label4.Text = "Booking failed. (Bill insertion error)";
            }
        }
    }
}
