using Microsoft.AspNetCore.Identity;
using System.Data;
using System.Data.SqlClient;

namespace tourism_core.Models
{
    public class ProfileDB
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-OPC3Q04C\SQLEXPRESS;database=tourism;Integrated Security=True");

        public List<Profilecls> selectcart(int userid)
        {
            List<Profilecls> cartlist = new List<Profilecls>();

            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectcart", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@userid", userid);

                con.Open();

                SqlDataReader sdr = cmd.ExecuteReader();

                while (sdr.Read())
                {
                    Profilecls obj = new Profilecls();

                    obj.cartid = Convert.ToInt32(sdr["cartid"]);
                    obj.user_id = Convert.ToInt32(sdr["user_id"]);
                    obj.tp_id = Convert.ToInt32(sdr["tp_id"]);
                    obj.date = Convert.ToDateTime(sdr["added_date"]);
                    obj.visitstatus = sdr["visitstatus"].ToString();

                    obj.tp_name = sdr["ts_name"].ToString();
                    obj.tp_desc = sdr["ts_description"].ToString();
                    obj.tp_img = sdr["ts_img"].ToString();

                    cartlist.Add(obj);
                }

                con.Close();

                return cartlist;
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

        public List<Feedback> userfeedback(int userid)
        {
            var getdata = new List<Feedback>();
            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectuserfeedback", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("userid", userid);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    var getdatas = new Feedback();
                    {
                        getdatas.feed_id = Convert.ToInt32(dr["feed_id"]);
                        getdatas.user_id = Convert.ToInt32(dr["user_id"]);
                        getdatas.tp_id = Convert.ToInt32(dr["tp_id"]);
                        getdatas.rating = Convert.ToInt32(dr["rating"]);
                        getdatas.feedbackmsg = dr["feedback"].ToString();
                        getdatas.feed_status = dr["status"].ToString();
                        getdatas.uname = dr["uname"].ToString();
                        getdatas.tp_name = dr["ts_name"].ToString();
                        getdatas.tp_desc = dr["ts_description"].ToString();
                        getdatas.tp_img = dr["ts_img"].ToString();
                    }
                    getdata.Add(getdatas);
                }
                con.Close();
                return getdata;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open) { con.Close(); }
                throw;
            }
        }
    }
}