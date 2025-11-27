using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Data;
using System.Data.SqlClient;


public class Service : IService
{
    
    private string ConnectionString = @"server=DESKTOP-36HK6OQ;database=Project;Integrated security=true";

   
    public string balancheck(string accno)
    {
        string balance = "";
        string sql = "SELECT balance FROM dbo.account WHERE accountnumber = @AccNo";

        
        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@AccNo", accno);

            try
            {
                con.Open();
                object result = cmd.ExecuteScalar(); 

                if (result != null && result != DBNull.Value)
                {
                    // Convert the result to string. If 'balance' is an INT/DECIMAL/MONEY type
                    // in SQL, this safely retrieves the value.
                    balance = result.ToString();
                }
            }
            catch (Exception ex)
            {
                // In a real service, you would log the exception here.
                // For debugging, you might throw a specific error, but for now, just return empty/0.
                System.Diagnostics.Trace.WriteLine("Balance Check Error: " + ex.Message);
            }
            finally
            {
               
            }
        }
        return balance;
    }

    
    public int updateamount(string accno, int uid, int amount)
    {
        int rowsAffected = 0;
        // Use WHERE clauses for both account number and user ID for security
        string sql = "UPDATE dbo.account SET balance = @Amount WHERE user_id = @UID AND accountnumber = @AccNo";

        
        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
           
            cmd.Parameters.AddWithValue("@Amount", amount);
            cmd.Parameters.AddWithValue("@UID", uid);
            cmd.Parameters.AddWithValue("@AccNo", accno);

            try
            {
                con.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
               
                System.Diagnostics.Trace.WriteLine("Update Amount Error: " + ex.Message);
            }
            finally
            {
                
            }
        }
        return rowsAffected;
    }

    
    public string GetData(int value)
    {
        return string.Format("You entered: {0}", value);
    }

    public CompositeType GetDataUsingDataContract(CompositeType composite)
    {
        if (composite == null)
        {
            throw new ArgumentNullException("composite");
        }
        if (composite.BoolValue)
        {
            composite.StringValue += "Suffix";
        }
        return composite;
    }
}
