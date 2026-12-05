using Microsoft.AspNetCore.Identity;
using System.Data;
using System.Data.SqlClient;

namespace tourism_core.Models
{

	public class Admindb
	{
		SqlConnection con = new SqlConnection(@"server=LAPTOP-OPC3Q04C\SQLEXPRESS;database=tourism;Integrated Security=True");

        public string RegisterAdmin(Admininsert adminobj)
        {
            try
            {
                // Get maximum logid
                SqlCommand maxcmd = new SqlCommand("spt_MaxIdLogin", con);
                maxcmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                int mid = Convert.ToInt32(maxcmd.ExecuteScalar());

                int regid;

                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }

                con.Close();

                // Use same ID for user table
                adminobj.aid = regid;
                adminobj.regid = regid;
                adminobj.type = "admin";

                // Insert user
                insertadmin(adminobj);

                // Insert login
                //insertlogu(loginobj);

                return "User registered successfully";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                return ex.Message;
            }
        }

        public string insertadmin(Admininsert objcls)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("sp_admininsert", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("aid", objcls.aid);
				cmd.Parameters.AddWithValue("ana", objcls.aname);
				cmd.Parameters.AddWithValue("ano", objcls.ano);
				cmd.Parameters.AddWithValue("amail", objcls.amail);
				con.Open();
				int i=cmd.ExecuteNonQuery();
				if(i== 1) 
				{
                    SqlCommand cmd1 = new SqlCommand("spt_logininsert", con);
                    cmd1.CommandType = CommandType.StoredProcedure;
                    cmd1.Parameters.AddWithValue("@regid", objcls.regid);
                    cmd1.Parameters.AddWithValue("@username", objcls.username);
                    cmd1.Parameters.AddWithValue("@password", objcls.password);
                    cmd1.Parameters.AddWithValue("@type", objcls.type);
                    int j=cmd1.ExecuteNonQuery();
                    if (j== 1 && i==1)
					{
                        return ("admin created succesfully");
                    }
                    else
                    {
                        return ("invalid login");
                    }
                }
				con.Close();
				return ("admin created succesfully");

			}
			catch (Exception ex) 
			{
				if(con.State == ConnectionState.Open)
				{
					con.Close();
				}return ex.Message.ToString();
			} 
		}

        public (int cid, string type) LoginDB(Admininsert objcls)
        {
            try
            {
                int cid = 0;
                int regid = 0;
                string type = "";
                SqlCommand cmd = new SqlCommand("spt_login", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@username", objcls.username);
                cmd.Parameters.AddWithValue("@password", objcls.password);
                con.Open();
                cid = Convert.ToInt32(cmd.ExecuteScalar().ToString());
                if(cid == 1)
                {
                    SqlCommand cmdr = new SqlCommand("spt_logid",con);
                    cmdr.CommandType = CommandType.StoredProcedure;
                    cmdr.Parameters.AddWithValue("@username", objcls.username);
                    cmdr.Parameters.AddWithValue("@password", objcls.password);
                    regid = Convert.ToInt32(cmd.ExecuteScalar().ToString());

                    cid = Convert.ToInt32(cmd.ExecuteScalar().ToString());
                    SqlCommand cmd1 = new SqlCommand("spt_logintype", con);
                    cmd1.Parameters.AddWithValue("@regid", regid);
                    cmd1.CommandType = CommandType.StoredProcedure;

                    type = cmd1.ExecuteScalar().ToString();
                }
                con.Close();
                return (cid,type);

            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
    }
}
