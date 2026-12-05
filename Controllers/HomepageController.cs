using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using tourism_core.Models;

namespace tourism_core.Controllers
{
    public class HomepageController : Controller
    {
        Logindb dbobj = new Logindb();
        Spotviewdb spotdbobj = new Spotviewdb();
        public IActionResult Homepage()
        {
            List<Tourspotcls> spotlist = dbobj.selectallspots();

            List<Tourspotcls> catlist = dbobj.selectallcategory();
            ViewBag.catlist = catlist;

            int? userid = HttpContext.Session.GetInt32("uid");

            if (userid != null)
            {
                ViewBag.cartSpotIds = spotdbobj.selectcartspots(userid.Value);
            }
            else
            {
                ViewBag.cartSpotIds = new List<int>();
            }

            return View(spotlist);
        }
        public IActionResult categoryhomepage(int catid)
        {
            List<Tourspotcls> spotlist = dbobj.selectallspotswithcat(catid);
            List<Tourspotcls> catlist = dbobj.selectallcategory();
            ViewBag.catlist = catlist;
            return View("Homepage", spotlist);
        }
        [HttpPost]
        public IActionResult cartinsert(int spotid, Profilecls clsobj)
        {
            int? userid = HttpContext.Session.GetInt32("uid");

            if (userid == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Please login first."
                });
            }

            try
            {
                clsobj.date = DateTime.Now;
                clsobj.user_id = userid.Value;

                string resp = spotdbobj.insertcart(
                    spotid,
                    userid.Value,
                    clsobj
                );

                return Json(new
                {
                    success = true,
                    message = "Added to cart!"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
