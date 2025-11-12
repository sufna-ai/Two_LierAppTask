using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace Two_LierAppTask
{
    public class ConCls
    {
        SqlConnection con;
        SqlCommand cmd;
        public ConCls()
        {
            con = new SqlConnection(@"server=DESKTOP-EVLKJKC\SQLEXPRESS;database=TwoThreeArch;integrated security=true");
        }
        public void ConClose()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
        public int fn_ExecuteNoneQuery(string qry)
        {
            ConClose();
            cmd = new SqlCommand(qry, con);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            return i;
        }
        public string fn_ExecuteScalar(string qry)
        {
            ConClose();
            cmd = new SqlCommand(qry, con);
            con.Open();
            string res = cmd.ExecuteScalar().ToString();
            return res;
        }
        public SqlDataReader fn_DataReader(string qry)
        {
            ConClose();
            cmd = new SqlCommand(qry, con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            return dr;
        }
        public DataSet fn_Dataset(string qry)
        {
            ConClose();
            SqlDataAdapter da = new SqlDataAdapter(qry, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
    }
}