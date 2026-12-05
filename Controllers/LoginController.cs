using Microsoft.AspNetCore.Mvc;
using tourism_core.Models;
using System.Linq.Expressions;

namespace tourism_core.Controllers
{
    public class LoginController : Controller
    {
        Logindb dbobj=new Logindb();
        public IActionResult Loginpage()
        {
            List<Tourspotcls> catlist = dbobj.selectallcategory();
            ViewBag.catlist = catlist;
            return View();
        }
        public IActionResult login(Logincls clsobj)
        {
            try
            {
                (int,int,string) resp = dbobj.Loginfn(clsobj);
                int id = resp.Item2;
                if (resp.Item1 == 1)
                {
                    HttpContext.Session.SetInt32("uid", id);
                    
                    if (resp.Item3 == "user")
                    {
                        HttpContext.Session.SetString("uname", clsobj.username);
                        return RedirectToAction("Homepage", "Homepage");
                    }
                    else if (resp.Item3 == "admin")
                    {
                        return RedirectToAction("adminregisterpage", "Admininsert");
                    }
                }
                else
                {
                    TempData["msg"] = "Invalid username or password";
                }
                //TempData["msg"] = resp;
                //return RedirectToAction("adminregisterpage");
                
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Loginpage");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Homepage", "Homepage");
        }

    }
}
