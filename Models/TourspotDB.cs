using Microsoft.AspNetCore.Identity;
using System.Data;
using System.Data.SqlClient;

namespace tourism_core.Models
{
    public class TourspotDB
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-OPC3Q04C\SQLEXPRESS;database=tourism;Integrated Security=True");

        public string insertcat(Spotcategory tobjcls)
        {
            try
            {

                SqlCommand cmd = new SqlCommand("spt_insertcatspot", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@catname", tobjcls.cat_name);
                cmd.Parameters.AddWithValue("@catimg", tobjcls.cat_img);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Category inserted successfully");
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

        public string editcat(Spotcategory tobjcls,int catid)
        {
            try
            {

                SqlCommand cmd = new SqlCommand("spt_updatecat", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@catid", catid);
                cmd.Parameters.AddWithValue("@cat_name", tobjcls.cat_name);
                cmd.Parameters.AddWithValue("@ts_img", tobjcls.cat_img);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Category updated successfully");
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
        public string insertspot(Tourspotcls insobj)
        {
            try { 
            SqlCommand cmd= new SqlCommand("spt_insertspot",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@userid", insobj.user_id);
            cmd.Parameters.AddWithValue("@catid", insobj.catid);
            cmd.Parameters.AddWithValue("@tsname", insobj.tp_name);
            cmd.Parameters.AddWithValue("@tsdesc", insobj.tp_desc);
            cmd.Parameters.AddWithValue("@tsimg", insobj.tp_img);
            cmd.Parameters.AddWithValue("@latitude", insobj.latitude);
            cmd.Parameters.AddWithValue("@longitude", insobj.longitude);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return ("spot inserted successfully");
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
