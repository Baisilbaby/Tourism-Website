using Microsoft.AspNetCore.Identity;
using System.Data;
using System.Data.SqlClient;

namespace tourism_core.Models
{
	public class Userdb
	{
		SqlConnection con=new SqlConnection(@"server=LAPTOP-OPC3Q04C\SQLEXPRESS;database=tourism;Integrated Security=True");
        public string RegisterUser(Userinsert userobj)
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
                userobj.uid = regid;
                userobj.regid = regid;
                userobj.type = "user";

                // Insert user
                insertuser(userobj);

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

        public string insertuser(Userinsert objcls)
		{
			try
			{

				SqlCommand cmd = new SqlCommand("sp_userinsert", con);
				cmd.CommandType = CommandType.StoredProcedure;
                SqlCommand cmd1 = new SqlCommand("spt_logininsert", con);
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@uid", objcls.uid);
				cmd.Parameters.AddWithValue("@una", objcls.uname);
				cmd.Parameters.AddWithValue("@uno", objcls.uno);
				cmd.Parameters.AddWithValue("@umail", objcls.umail);

                //login
                cmd1.Parameters.AddWithValue("@regid", objcls.regid);
                cmd1.Parameters.AddWithValue("@username", objcls.username);
                cmd1.Parameters.AddWithValue("@password", objcls.password);
                cmd1.Parameters.AddWithValue("@type", objcls.type);
                con.Open();
				cmd.ExecuteNonQuery();
                cmd1.ExecuteNonQuery();
                con.Close();
				return ("User inserted successfully");

                
               
                

            }
			catch (Exception ex)
			{
				if(con.State==ConnectionState.Open) 
				{
					con.Close();
				}
				return ex.Message.ToString();
			}
		}

        public string insertlogu(Logincls objcls)
        {
            try
            {

                SqlCommand cmd = new SqlCommand("spt_logininsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@regid", objcls.regid);
                cmd.Parameters.AddWithValue("@username", objcls.username);
                cmd.Parameters.AddWithValue("@password", objcls.password);
                cmd.Parameters.AddWithValue("@type", objcls.type);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("login inserted successfully");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }
    }
}
