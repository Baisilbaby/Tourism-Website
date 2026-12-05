using Microsoft.AspNetCore.Mvc;
using tourism_core.Models;
using System.Linq.Expressions;

namespace tourism_core.Controllers
{
	public class AdmininsertController : Controller
	{
		Admindb dbobj=new Admindb();
        Logindb logdbobj = new Logindb();
        public IActionResult adminregisterpage()
		{
            List<Tourspotcls> catlist = logdbobj.selectallcategory();
            ViewBag.catlist = catlist;
            return View();
		}
		public IActionResult admininsert(Admininsert clsobj)
		{
			try
			{
				string resp = dbobj.RegisterAdmin(clsobj);
				TempData["msg"] = resp;
				return RedirectToAction("adminregisterpage");
			}
			catch (Exception ex) 
			{
				TempData["msg"]=ex.Message;
			}
			return RedirectToAction("adminregisterpage");
		}
	}
}
