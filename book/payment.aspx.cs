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

    public partial class payment : System.Web.UI.Page
    {
        connection obj = new connection();


        bal2.ServiceClient wcfClient = new bal2.ServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["uid"] != null)
                {

                    string cv = "SELECT TOP 1 grandtotal FROM dbo.bill WHERE user_id=" + Session["uid"] + " ORDER BY billid DESC";

                    string f = obj.Fn_Scalar(cv);

                    if (!string.IsNullOrEmpty(f))
                    {
                        txtPayAmount.Text = f;
                    }
                    else
                    {
                        txtPayAmount.Text = "0";
                    }
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Session["uid"] == null)
            {
                pnlAccount.Visible = true;
                return;
            }


            string kl = "INSERT INTO dbo.account (user_id, accounttype, accountnumber, balance) VALUES (" +
                Session["uid"] + ", " +
                "'" + ddlAccType.SelectedItem.Text + "', " +
                "'" + txtAccNumber.Text + "', " +
                txtBalance.Text + ")";

            int i = obj.Fn_Nonquery(kl);
            if (i == 1)
            {
                pnlPayment.Visible = true;
                pnlAccount.Visible = false;
            }
            else
            {
                pnlAccount.Visible = true;
                pnlPayment.Visible = false;
            }
        }

        protected void txtAccNumber_TextChanged(object sender, EventArgs e)
        {
            if (Session["uid"] != null && !string.IsNullOrEmpty(txtAccNumber.Text))
            {

                string p = "select count(accountnumber) from dbo.account where user_id=" + Session["uid"] + " and accountnumber='" + txtAccNumber.Text + "'";
                string f = obj.Fn_Scalar(p);

                int r = 0;
                if (int.TryParse(f, out r) && r == 1)
                {
                    pnlPayment.Visible = true;
                    pnlAccount.Visible = false;
                }
                else
                {
                    pnlAccount.Visible = true;
                    pnlPayment.Visible = false;
                }
            }
        }

        protected void btnPay_Click(object sender, EventArgs e)
        {
            bal2.ServiceClient obj3 = new bal2.ServiceClient();
            string o = obj3.balancheck(txtAccNumber.Text);
            int r = Convert.ToInt32(txtPayAmount.Text);
            int n = Convert.ToInt32(o);
            if (n < r)
            {
                lblPayStatus.Text = "insufficent balance";
            }
            else
            {
                string f = "select productid from order_tab where user_id=" + Session["uid"] + "and status='order'";
                SqlDataReader dr = obj.Fn_Reader(f);
                List<string> pdlist = new List<string>();
                while (dr.Read())
                {
                    pdlist.Add((dr["productid"].ToString()));
                }
                foreach (string productid in pdlist)
                {
                    string d = "select * from order_tab where productid=" + productid + "and user_id=" + Session["uid"] + "";
                    SqlDataReader dv = obj.Fn_Reader(d);
                    string qty = "";
                    while (dv.Read())
                    {
                        qty = (dv["quantity"].ToString());
                    }
                    string vb = "update order_tab set status='payed' where user_id=" + Session["uid"] + "and productid=" + productid + "";
                    int i = obj.Fn_Nonquery(vb);


                    string b = "select stock from products_tab where productid=" + productid + "";
                    string ni = obj.Fn_Scalar(b);
                    int oldStock = Convert.ToInt32(ni);

                    int orderedQty = Convert.ToInt32(qty);

                    int updatedStock = oldStock - orderedQty;

                    string up = "update products_tab set stock=" + updatedStock + " where productid=" + productid;
                    int aw = obj.Fn_Nonquery(up);

                }
                string df = "select balance from account where user_id=" + Session["uid"] + "and accountnumber='" + txtAccNumber.Text + "'";
                string gh = obj.Fn_Scalar(df);
                int jk = Convert.ToInt32(gh);
                int kl = Convert.ToInt32(txtPayAmount.Text);
                int ds = jk - kl;
                int uid = Convert.ToInt32(Session["uid"]);
                int j = obj3.updateamount(txtAccNumber.Text, uid, ds);
                lblPayStatus.Text = "payed";


            }
        }
    }
}