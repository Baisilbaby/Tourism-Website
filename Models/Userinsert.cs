using System.Data;
using System.Data.SqlClient;

namespace tourism_core.Models
{
	public class Userinsert
	{
		public int uid { get; set; }
		public string? uname { get; set; }
		public int uno { get; set; }
		public string? umail { get; set; }

        //login
        public int logid { get; set; }
        public int regid { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
        public string? type { get; set; }

    }
    //public class Loginclss
    //{
    //    public int logid { get; set; }
    //    public int regid { get; set; }
    //    public string? username { get; set; }
    //    public int? password { get; set; }
    //    public string? type { get; set; }
    //}
}
