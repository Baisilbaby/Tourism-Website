namespace tourism_core.Models
{
    public class Profilecls
    {
        //category
        public int catid { get; set; }
        public string? cat_name { get; set; }
        public string? cat_img { get; set; }

        //TOURSPOT
        public int tp_id { get; set; }
        public int user_id { get; set; }
        public string? tp_name { get; set; }
        public string? tp_desc { get; set; }
        public string? tp_img { get; set; }
        //TOURSPOT LOCATION
        public double latitude { get; set; }
        public double longitude { get; set; }
        //cart
        public int cartid { get; set; }
        public DateTime date {  get; set; }
        public string? visitstatus {  get; set; }
    }
   
}
