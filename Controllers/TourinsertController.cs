using Microsoft.AspNetCore.Mvc;
using tourism_core.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
namespace tourism_core.Controllers
{
    public class TourinsertController : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        public TourinsertController(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }
        TourspotDB dbobj = new TourspotDB();
        public IActionResult Catinsert_pageload()
        {
            return View();
        }

        public IActionResult Spotinsert_pageload()
        {
            List<Spotcategory> catlist = dbobj.Selectcategory();
            ViewBag.selcat = new SelectList(catlist, "catid", "cat_name");
            return View();
        }
        public IActionResult Catinsert_click(Spotcategory objcls, IFormFile SingleFile)
        {
            try
            {
                if (SingleFile != null && SingleFile.Length > 0)
                {
                    string uploadfolder = Path.Combine(_hostingEnvironment.WebRootPath, "photos");
                    string uniquefilename = Guid.NewGuid().ToString() + "_" + Path.GetFileName(SingleFile.FileName);//guid.newguid is used for making unique image names
                    string filepath = Path.Combine(uploadfolder, uniquefilename);
                    objcls.cat_img = "/photos/" + uniquefilename;
                    //images save to folder(in solution explorer)
                    using (var stream = System.IO.File.Create(filepath))
                    {
                        SingleFile.CopyTo(stream);
                    }

                }
                string resp = dbobj.insertcat(objcls);
                TempData["msg"] = resp;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Catinsert_pageload");
        }
        private List<SelectListItem> Getcategory()
        {
            var cats = dbobj.Selectcategory();
            var districtsbystate = cats.Select(a => new SelectListItem() { Value = a.catid.ToString(), Text = a.cat_name }).ToList();
            return districtsbystate;
        }

        public IActionResult spotinsert_click(Tourspotcls tpobjcls, IFormFile SingleFile)
        {
            try
            {
                double lat = tpobjcls.latitude;
                double lon = tpobjcls.longitude;
                int? uid = HttpContext.Session.GetInt32("uid");

                if (uid == null)
                {
                    TempData["msg"] = "Please login first";
                }

                tpobjcls.user_id = uid.Value;
                if (SingleFile != null && SingleFile.Length > 0)
                {
                    string uploadfolder = Path.Combine(_hostingEnvironment.WebRootPath, "photos");
                    string uniquefilename = Guid.NewGuid().ToString() + "_" + Path.GetFileName(SingleFile.FileName);//guid.newguid is used for making unique image names
                    string filepath = Path.Combine(uploadfolder, uniquefilename);
                    tpobjcls.tp_img = "/photos/" + uniquefilename;
                    //images save to folder(in solution explorer)
                    using (var stream = System.IO.File.Create(filepath))
                    {
                        SingleFile.CopyTo(stream);
                    }

                }
                string resp = dbobj.insertspot(tpobjcls);
                TempData["msg"] = resp;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Spotinsert_pageload");
        }
        public IActionResult editcategory_pagload(int catid)
        {
            List<Spotcategory> catlist = dbobj.Selectcategory();
            ViewBag.selcat = new SelectList(catlist, "catid", "cat_name","cat_img");
            return View(catlist);
        }
        public IActionResult edit_category(Spotcategory objcls,int catid, IFormFile SingleFile,string oldimage)
        {
            try
            {
                // Keep old image by default
                objcls.cat_img = oldimage;
                if (SingleFile != null && SingleFile.Length > 0)
                {
                    string uploadfolder = Path.Combine(_hostingEnvironment.WebRootPath, "photos");
                    string uniquefilename = Guid.NewGuid().ToString() + "_" + Path.GetFileName(SingleFile.FileName);//guid.newguid is used for making unique image names
                    string filepath = Path.Combine(uploadfolder, uniquefilename);
                    objcls.cat_img = "/photos/" + uniquefilename;
                    //images save to folder(in solution explorer)
                    using (var stream = System.IO.File.Create(filepath))
                    {
                        SingleFile.CopyTo(stream);
                    }

                }
                string resp = dbobj.editcat(objcls,catid);
                TempData["msg"] = resp;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("editcategory_pagload");
        }

       
    }
}
