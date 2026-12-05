using Microsoft.AspNetCore.Identity;
using System.Data;
using System.Data.SqlClient;

namespace tourism_core.Models
{
    public class Logindb
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-OPC3Q04C\SQLEXPRESS;database=tourism;Integrated Security=True");
        //public string logininsert()
        //{

        //}
        public (int cid, int regid, string type) Loginfn(Logincls objcls)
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
                if (cid == 1)
                {
                    SqlCommand cmdr = new SqlCommand("spt_loginId", con);
                    cmdr.CommandType = CommandType.StoredProcedure;
                    cmdr.Parameters.AddWithValue("@una", objcls.username);
                    cmdr.Parameters.AddWithValue("@pw", objcls.password);
                    regid = Convert.ToInt32(cmdr.ExecuteScalar().ToString());

                    //cid = Convert.ToInt32(cmd.ExecuteScalar().ToString());
                    SqlCommand cmd1 = new SqlCommand("spt_logintype", con);
                    cmd1.Parameters.AddWithValue("@regid", regid);
                    cmd1.CommandType = CommandType.StoredProcedure;

                    type = cmd1.ExecuteScalar().ToString();
                }
                con.Close();
                return (cid, regid, type);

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

        public List<Tourspotcls> selectallspots()
        {
            var getdata = new List<Tourspotcls>();
            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectallspots", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var ob = new Tourspotcls
                    {
                        tp_id = Convert.ToInt32(sdr["tourspot_id"]),
                        user_id = Convert.ToInt32(sdr["user_id"]),
                        catid = Convert.ToInt32(sdr["catid"]),
                        tp_name = sdr["ts_name"].ToString(),
                        tp_desc = sdr["ts_description"].ToString(),
                        tp_img = sdr["ts_img"].ToString(),
                        latitude = Convert.ToDouble(sdr["latitude"]),
                        longitude = Convert.ToDouble(sdr["longitude"]),
                        cat_name = sdr["tourspot_category"].ToString()
                };
                    getdata.Add(ob);
                }
                con.Close();
                return getdata;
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
        //select category sliding div
        public List<Tourspotcls> selectallcategory()
        {
            var getdata = new List<Tourspotcls>();
            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectallcat", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var ob = new Tourspotcls
                    {
                        catid = Convert.ToInt32(sdr["catid"]),
                        cat_name = sdr["tourspot_category"].ToString(),
                        cat_img = sdr["tourspot_img"].ToString(),
                    };
                    getdata.Add(ob);
                }
                con.Close();
                return getdata;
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

        public List<Tourspotcls> selectallspotswithcat(int catid)
        {
            var getdata = new List<Tourspotcls>();
            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectallspotswithcat", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@catid", catid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var ob = new Tourspotcls
                    {
                        tp_id = Convert.ToInt32(sdr["tourspot_id"]),
                        user_id = Convert.ToInt32(sdr["user_id"]),
                        catid = Convert.ToInt32(sdr["catid"]),
                        tp_name = sdr["ts_name"].ToString(),
                        tp_desc = sdr["ts_description"].ToString(),
                        tp_img = sdr["ts_img"].ToString(),
                        latitude = Convert.ToDouble(sdr["latitude"]),
                        longitude = Convert.ToDouble(sdr["longitude"]),

                    };
                    getdata.Add(ob);
                }
                con.Close();
                return getdata;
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
