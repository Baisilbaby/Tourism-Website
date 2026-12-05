using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace tourism_core.Models
{
    public class Spotviewdb
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-OPC3Q04C\SQLEXPRESS;database=tourism;Integrated Security=True");
        public Tourspotcls spotview(int spotid)
        {
            Tourspotcls getdata = new Tourspotcls();
            try
            {
                SqlCommand cmd = new SqlCommand("spt_spotview", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@tourspot_id", spotid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    getdata.tp_id = Convert.ToInt32(sdr["tourspot_id"]);
                    getdata.user_id = Convert.ToInt32(sdr["user_id"]);
                    getdata.catid = Convert.ToInt32(sdr["catid"]);
                    getdata.tp_name = sdr["ts_name"].ToString();
                    getdata.tp_desc = sdr["ts_description"].ToString();
                    getdata.tp_img = sdr["ts_img"].ToString();
                    getdata.latitude = Convert.ToDouble(sdr["latitude"]);
                    getdata.longitude = Convert.ToDouble(sdr["longitude"]);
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
        public List<Feedback> spotfeedbacks(int spotid)
        {
            var getdata = new List<Feedback>();
            try 
            {
                SqlCommand cmd=new SqlCommand("spt_selectspotfeedback",con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("tp_id",spotid);
                
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    var getdatas=new Feedback();
                    {
                        getdatas.feed_id = Convert.ToInt32(dr["feed_id"]);
                        getdatas.user_id = Convert.ToInt32(dr["user_id"]);
                        getdatas.tp_id = Convert.ToInt32(dr["tp_id"]);
                        getdatas.rating = Convert.ToInt32(dr["rating"]);
                        getdatas.feedbackmsg = dr["feedback"].ToString();
                        getdatas.feed_status = dr["status"].ToString();
                        getdatas.uname = dr["uname"].ToString();
                    }
                    getdata.Add(getdatas);
                }
                con.Close() ;
                return getdata;
            }
            catch(Exception ) 
            {
                if(con.State == ConnectionState.Open) { con.Close(); }throw;
            }
        }
        public string Addmoreimagesdb(int spotid, Moreimages objcls)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spt_insertxtraimages", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("tourspot_id", spotid);
                cmd.Parameters.AddWithValue("user_id", objcls.user_id);
                cmd.Parameters.AddWithValue("img", objcls.xtra_img);
                con.Open();
                int cid = cmd.ExecuteNonQuery();
                if (cid == 1)
                {
                    return ("Added extra images");
                }
                else
                {
                    return ("invalid");
                }
                con.Close();
                return ("Added extra images");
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
        public List<Moreimages> spotviewxtraimages(int spotid)
        {
            var obj = new List<Moreimages>();
            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectxtraimages", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@tourspot_id", spotid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var ob = new Moreimages
                    {
                        tpimg_id = Convert.ToInt32(sdr["tourspotimg_id"]),
                        tp_id = Convert.ToInt32(sdr["tourspot_id"]),
                        user_id = Convert.ToInt32(sdr["user_id"]),
                        xtra_img = sdr["img"].ToString()
                    };
                    obj.Add(ob);
                }
                con.Close();
                return obj;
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

        //DROPDOWN LIST BINDING NOT CATEGORY SLIDING DIV
        public List<Spotcategory> Selectcategory()
        {
            var getdata = new List<Spotcategory>();
            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectallcat", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var ob = new Spotcategory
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
        public string editspot(Tourspotcls insobj, int spotid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spt_updatespot", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@spotid", spotid);
                cmd.Parameters.AddWithValue("@catid", insobj.catid);
                cmd.Parameters.AddWithValue("@ts_name", insobj.tp_name);
                cmd.Parameters.AddWithValue("@ts_description", insobj.tp_desc);
                cmd.Parameters.AddWithValue("@ts_img", insobj.tp_img);
                cmd.Parameters.AddWithValue("@latitude", insobj.latitude);
                cmd.Parameters.AddWithValue("@longitude", insobj.longitude);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("spot updated successfully");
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
        public List<Tourspotcls> editproductgrid()
        {
            List<Tourspotcls> spotlist = new List<Tourspotcls>();

            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectallspots", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Tourspotcls obj = new Tourspotcls();

                    obj.tp_id = Convert.ToInt32(dr["tourspot_id"]);
                    obj.user_id = Convert.ToInt32(dr["user_id"]);
                    obj.catid = Convert.ToInt32(dr["catid"]);
                    obj.tp_name = dr["ts_name"].ToString();
                    obj.tp_desc = dr["ts_description"].ToString();
                    obj.tp_img = dr["ts_img"].ToString();
                    obj.latitude = Convert.ToDouble(dr["latitude"]);
                    obj.longitude = Convert.ToDouble(dr["longitude"]);

                    spotlist.Add(obj);
                }

                con.Close();
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return spotlist;
        }


        public string insertcart(int spotid, int userid, Profilecls clsobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spt_insertcart", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@userid", userid);
                cmd.Parameters.AddWithValue("@tp_id", spotid);
                cmd.Parameters.AddWithValue("@date", clsobj.date);
                cmd.Parameters.AddWithValue("@status", "not visited");

                con.Open();

                int i = cmd.ExecuteNonQuery();

                con.Close();

                if (i > 0)
                {
                    return "added to cart";
                }
                else
                {
                    return "invalid login";
                }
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
        public List<int> selectcartspots(int userid)
        {
            List<int> cartspots = new List<int>();

            try
            {
                SqlCommand cmd = new SqlCommand("spt_selectcartspots", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userid", userid);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cartspots.Add(Convert.ToInt32(dr["tp_id"]));
                }

                dr.Close();
                con.Close();

                return cartspots;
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
        public string insertfeed(int userid, int spotid, Feedback clsobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spt_updatefeed", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@user_id", userid);
                cmd.Parameters.AddWithValue("@tp_id", spotid);
                cmd.Parameters.AddWithValue("@rating", clsobj.rating);
                cmd.Parameters.AddWithValue("@feed_msg", clsobj.feedbackmsg);
                cmd.Parameters.AddWithValue("@feed_status", clsobj.feed_status);

                con.Open();

                int i = cmd.ExecuteNonQuery();

                con.Close();

                if (i > 0)
                {
                    return ("feedback added successfully");
                }
                else
                {
                    return ("feedback not successfully");

                }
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

        public string markvisited(int userid, int spotid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spt_markvisited", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@user_id", userid);
                cmd.Parameters.AddWithValue("@tp_id", spotid);

                con.Open();

                int i = cmd.ExecuteNonQuery();

                con.Close();

                if (i > 0)
                    return "visited";

                return "not visited";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                return ex.Message;
            }
        }
        public string visited(int userid, int spotid,int date,int time,string feedstatus)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spt_insertvisitandallowfeedback", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@userid", userid);
                cmd.Parameters.AddWithValue("@tp_id", spotid);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@time", time);
                cmd.Parameters.AddWithValue("@status",feedstatus);


                con.Open();

                int i = cmd.ExecuteNonQuery();

                con.Close();

                if (i > 0)
                    return "added to visited";

                return "not added visited";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                return ex.Message;
            }
        }
        public bool checkvisited(int userid, int spotid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spt_checkvisited", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@userid", userid);
                cmd.Parameters.AddWithValue("@tp_id", spotid);

                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                con.Close();

                if (count > 0)
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                return false;
            }
        }
        public string checkfeedbackstatus(int userid, int spotid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "spt_checkfeedbackstatus",
                    con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@user_id", userid);
                cmd.Parameters.AddWithValue("@tp_id", spotid);

                con.Open();

                string status = Convert.ToString(cmd.ExecuteScalar());

                con.Close();

                return status;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                return "";
            }
        }
    }
}
