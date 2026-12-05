using Microsoft.AspNetCore.Mvc;
using tourism_core.Models;
using System.Linq.Expressions;

namespace tourism_core.Controllers
{
    public class ProfileController : Controller
    {
        ProfileDB dbobj=new ProfileDB();
        public IActionResult Profile_pageload()
        {
            int? userid = HttpContext.Session.GetInt32("uid");
            List<Profilecls> cartlist =dbobj.selectcart(userid.Value);
            List<Feedback> userfeedlist = dbobj.userfeedback(userid.Value);
            ViewBag.userfeed=userfeedlist;
            return View(cartlist);
        }
       
    }
}
