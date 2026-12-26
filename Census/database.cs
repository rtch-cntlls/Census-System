using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Census
{
    internal class database
    {
        DataTable datatable;
        SqlDataAdapter sqladapter;
        SqlCommand sqlCmd;
        SqlConnection sqlconn;
        String con;
        public database()
        {
            con = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\hansi\Desktop\C#\Census\Census\Database.mdf;Integrated Security=True";
            sqlconn = new SqlConnection(con);
            sqlconn.Open();
        }
        public int CMD(String sql)
        {
            sqlCmd = new SqlCommand(sql, sqlconn);
            return sqlCmd.ExecuteNonQuery();
        }
        public DataTable selectCMD(string sql)
        {
            datatable = new DataTable();
            sqladapter = new SqlDataAdapter(sql, sqlconn);
            sqladapter.Fill(datatable);
            sqladapter.Dispose();
            return datatable;
        }
    }
}
