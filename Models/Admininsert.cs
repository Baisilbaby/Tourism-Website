using System.Data;
using System.Data.SqlClient;

namespace tourism_core.Models
{
	public class Admininsert
	{
		public int aid { get; set; }
		public string? aname { get; set; }
		public int ano { get; set; }
		public string? amail { get; set; }
        //login
        public int logid { get; set; }
        public int regid { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
        public string? type { get; set; }
    }
}
