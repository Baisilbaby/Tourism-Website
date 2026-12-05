namespace tourism_core.Models
{
    public class Spotcategory
    {
        public int catid { get; set; }
        public string? cat_name { get; set; }
        public string? cat_img { get; set; }
    }
    public class Tourspotcls
    {
        //category
        public int catid {  get; set; }
        public string? cat_name { get; set; }
        public string? cat_img { get;set; }

        //TOURSPOT
        public int tp_id { get; set; }
        public int user_id {  get; set; }
        public string? tp_name { get; set; }
        public string? tp_desc {  get; set; }
        public string? tp_img { get; set; }
        //TOURSPOT LOCATION
        public double latitude {  get; set; }
        public double longitude { get; set; }

    }
    public class Moreimages
    {
        public int tpimg_id { get; set; }
        public int tp_id { get; set; }
        public int user_id { get; set; }
        public string? xtra_img { get; set; }
    }
    public class Visit
    {
        public int visit_id { get; set; }
        public int user_id { get; set; }
        public int tp_id { get; set; }
        public string? date { get; set; }
        public string? time { get; set; }
        public string? feedstatus { get; set; }
    }
    public class Feedback
    {
        public int feed_id { get; set; }
        public int user_id { get; set; }
        public int tp_id { get; set; }
        public int rating { get; set; }
        public string? feedbackmsg { get; set; }
        public string? feed_status { get; set; }
        public string? uname { get; set; }
        public string? tp_name { get; set; }

        public string? tp_desc { get; set; }

        public string? tp_img { get; set; }
    }

}
