using Microsoft.AspNetCore.Mvc;
using tourism_core.Models;
using System.Linq.Expressions;

namespace tourism_core.Controllers
{
	public class UserinsertController : Controller
	{
		Userdb dbobj=new Userdb();
		Logindb logdbobj=new Logindb();
		public IActionResult userregisterpage()
		{
            List<Tourspotcls> catlist = logdbobj.selectallcategory();
            ViewBag.catlist = catlist;
            return View();
		}
		//[HttpPost]
		public IActionResult Userinsert(Userinsert objcls)
		{
			try
			{
                //string resp = dbobj.insertuser(objcls);
                string resp = dbobj.RegisterUser(objcls);
                TempData["msg"] = resp;
				return RedirectToAction("userregisterpage");
			}
			catch (Exception ex) 
			{
				TempData["msg"]=ex.Message;
			}
			return RedirectToAction("userregisterpage");
		}
	}
}
