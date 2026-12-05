using System.Data;
using System.Data.SqlClient;
namespace tourism_core.Models
{
    public class Logincls
    {
        public int logid { get; set; }
        public int regid { get; set; }

        public string? username { get; set; }
        public string? password { get; set; }
        public string? type { get; set; }
    }
}
