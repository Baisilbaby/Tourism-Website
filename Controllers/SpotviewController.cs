using Microsoft.AspNetCore.Mvc;
using tourism_core.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
namespace tourism_core.Controllers
{
    public class SpotviewController : Controller
    {
        Spotviewdb dbobj=new Spotviewdb();
        Logindb lodbobj = new Logindb();
        private readonly IWebHostEnvironment _hostingEnvironment;
        public SpotviewController(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }

        public IActionResult spotview_pagload(int spotid, string visitmsg)
        {
            Tourspotcls spotlist = dbobj.spotview(spotid);
            List<Moreimages> imglist =dbobj.spotviewxtraimages(spotid);
            List<Feedback> feedbacklist =dbobj.spotfeedbacks(spotid);
            List<Tourspotcls>allspotlist=lodbobj.selectallspots();
            int? userid =HttpContext.Session.GetInt32("uid");
            // Check whether user has visited
            bool isvisited = false;
            if (userid != null)
            {
                isvisited = dbobj.checkvisited(userid.Value,spotid);
            }
       // Check feedback status separately
            string feedbackstatus = "";
            if (userid != null)
            {
                feedbackstatus = dbobj.checkfeedbackstatus(userid.Value,spotid);
            }
            ViewBag.selimg = imglist;
            ViewBag.visitmsg = visitmsg;
            ViewBag.isvisited = isvisited;
            ViewBag.feedbackstatus = feedbackstatus;
            ViewBag.selfeed = feedbacklist;
            ViewBag.allspots=allspotlist;
            return View(spotlist);
        }
        public IActionResult addmoreimagesaction_pageload(int spotid)
        {
            ViewBag.spotid = spotid;
            return View();
        }
        public IActionResult moreimg_click(int spotid,Moreimages objcls, IFormFile SingleFile)
        {
            try
            {
                //userid been taken
                int? userid = HttpContext.Session.GetInt32("uid");
                //userid been send
                objcls.user_id = userid.Value;
                if (SingleFile != null && SingleFile.Length > 0)
                {
                    string uploadfolder = Path.Combine(_hostingEnvironment.WebRootPath, "photos");
                    string uniquefilename = Guid.NewGuid().ToString() + "_" + Path.GetFileName(SingleFile.FileName);//guid.newguid is used for making unique image names
                    string filepath = Path.Combine(uploadfolder, uniquefilename);
                    objcls.xtra_img = "/photos/" + uniquefilename;
                    //images save to folder(in solution explorer)
                    using (var stream = System.IO.File.Create(filepath))
                    {
                        SingleFile.CopyTo(stream);
                    }

                }
                string resp = dbobj.Addmoreimagesdb(spotid,objcls);
                TempData["msg"] = resp;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("addmoreimagesaction_pageload", new { spotid = spotid });
        }

        //IMAGES GALLERY
        public IActionResult imagegallery_load(int spotid)
        {
            List<Moreimages> imglist = dbobj.spotviewxtraimages(spotid);

            return View(imglist);

        }
        public IActionResult edittourspot_pageload(int spotid) 
        {
            List<Spotcategory> catlist = dbobj.Selectcategory();
            Tourspotcls spotlist =dbobj.spotview(spotid) ;
            ViewBag.selcat = new SelectList(catlist, "catid", "cat_name");
            return View(spotlist);
        }
        public IActionResult editspot_click(int spotid, Tourspotcls objcls, IFormFile SingleFile)
        {
            try
            {
                double lat = objcls.latitude;
                double lon = objcls.longitude;
                //userid been taken
                int? userid = HttpContext.Session.GetInt32("uid");
                //userid been send
                objcls.user_id = userid.Value;
                if (SingleFile != null && SingleFile.Length > 0)
                {
                    string uploadfolder = Path.Combine(_hostingEnvironment.WebRootPath, "photos");
                    string uniquefilename = Guid.NewGuid().ToString() + "_" + Path.GetFileName(SingleFile.FileName);//guid.newguid is used for making unique image names
                    string filepath = Path.Combine(uploadfolder, uniquefilename);
                    objcls.tp_img = "/photos/" + uniquefilename;
                    //images save to folder(in solution explorer)
                    using (var stream = System.IO.File.Create(filepath))
                    {
                        SingleFile.CopyTo(stream);
                    }

                }
                string resp = dbobj.editspot(objcls,spotid);
                TempData["msg"] = resp;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("edittourspot_pageload", new { spotid = spotid });
        }
        public IActionResult editproductgrid_pagload()
        {
            List<Tourspotcls> spotlist = dbobj.editproductgrid();
            List<Spotcategory> catlist = dbobj.Selectcategory();

            ViewBag.selcat = catlist;
            return View(spotlist);
        }
        public IActionResult editproductgrid_category(Tourspotcls objcls, int spotid, IFormFile SingleFile, string oldimage)
        {
            try
            {
                // Keep old image by default
                objcls.tp_img = oldimage;
                if (SingleFile != null && SingleFile.Length > 0)
                {
                    string uploadfolder = Path.Combine(_hostingEnvironment.WebRootPath, "photos");
                    string uniquefilename = Guid.NewGuid().ToString() + "_" + Path.GetFileName(SingleFile.FileName);//guid.newguid is used for making unique image names
                    string filepath = Path.Combine(uploadfolder, uniquefilename);
                    objcls.tp_img = "/photos/" + uniquefilename;
                    //images save to folder(in solution explorer)
                    using (var stream = System.IO.File.Create(filepath))
                    {
                        SingleFile.CopyTo(stream);
                    }

                }
                string resp = dbobj.editspot(objcls, spotid);
                TempData["msg"] = resp;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("editproductgrid_pagload");
        }
        //public IActionResult getdirect_click(Tourspotcls tpobjcls,int spotid)
        //{
        //    try
        //    {
        //        double lat = tpobjcls.latitude;
        //        double lon = tpobjcls.longitude;
        //        int? uid = HttpContext.Session.GetInt32("uid");

        //        if (uid == null)
        //        {
        //            TempData["msg"] = "Please login first";
        //        }

        //        tpobjcls.user_id = uid.Value;
               
        //        string resp = dbobj.getdirectiondb(spotid,tpobjcls);
        //        TempData["msg"] = resp;
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["msg"] = ex.Message;
        //    }
        //    return RedirectToAction("Spotinsert_pageload");
        //    return View();
        //}
        public IActionResult getdirection(int spotid, double livelat, double livelong)
        {
            try
            {
                Tourspotcls spot = dbobj.spotview(spotid);

                string googlemapsurl =
                    "https://www.google.com/maps/dir/?api=1"
                    + "&origin=" + livelat + "," + livelong
                    + "&destination=" + spot.latitude + "," + spot.longitude
                    + "&travelmode=driving";

                return Redirect(googlemapsurl);
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
                return RedirectToAction("spotview_pagload",
                    new { spotid = spotid });
            }
        }
        public IActionResult cartinsert(int spotid, Profilecls clsobj)
        {
            //userid been taken
            int? userid = HttpContext.Session.GetInt32("uid");
            //userid been send
            clsobj.date = DateTime.Now;
            clsobj.user_id = userid.Value;
            try
            {
                string resp = dbobj.insertcart(spotid, userid.Value, clsobj);
                TempData["msg"] = resp;
                return RedirectToAction("spotview_pagload", new { spotid = spotid });
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("spotview_pagload",new { spotid = spotid });
        }

        //public IActionResult feedback_pageload(int spotid)
        //{
        //    ViewBag.spotid = spotid;
        //    return View();
        //}
        public IActionResult feedback_click(
        int spotid,
        Feedback clsobj)
        {
            int? userid =
                HttpContext.Session.GetInt32("uid");

            if (userid == null)
            {
                TempData["msg"] = "Please login first";

                return RedirectToAction(
                    "spotview_pagload",
                    new
                    {
                        spotid = spotid
                    });
            }

            try
            {
                // FIRST CHECK:
                // Has the user visited?
                bool isvisited =
                    dbobj.checkvisited(
                        userid.Value,
                        spotid
                    );

                if (!isvisited)
                {
                    TempData["msg"] =
                        "You can give feedback only after visiting this place.";

                    return RedirectToAction(
                        "spotview_pagload",
                        new
                        {
                            spotid = spotid
                        });
                }


                // SECOND CHECK:
                // Has feedback already been uploaded?
                string feedbackstatus =
                    dbobj.checkfeedbackstatus(
                        userid.Value,
                        spotid
                    );

                if (feedbackstatus == "feedbackuploaded")
                {
                    TempData["msg"] =
                        "You have already submitted feedback for this place.";

                    return RedirectToAction(
                        "spotview_pagload",
                        new
                        {
                            spotid = spotid
                        });
                }


                // User ID
                clsobj.user_id =
                    userid.Value;


                // Update pending feedback
                string resp =
                    dbobj.insertfeed(
                        userid.Value,
                        spotid,
                        clsobj
                    );

                TempData["msg"] = resp;


                return RedirectToAction(
                    "spotview_pagload",
                    new
                    {
                        spotid = spotid
                    });
            }
            catch (Exception ex)
            {
                TempData["msg"] =
                    ex.Message;
            }


            return RedirectToAction(
                "spotview_pagload",
                new
                {
                    spotid = spotid
                });
        }

        //2.Haversine distance calculation
        private double CalculateDistance(
    double lat1,
    double lon1,
    double lat2,
    double lon2)
        {
            double R = 6371000;

            double dLat = DegreesToRadians(lat2 - lat1);
            double dLon = DegreesToRadians(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                +
                Math.Cos(DegreesToRadians(lat1))
                *
                Math.Cos(DegreesToRadians(lat2))
                *
                Math.Sin(dLon / 2)
                *
                Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(
                Math.Sqrt(a),
                Math.Sqrt(1 - a)
            );

            double distance = R * c;

            return distance;
        }
        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }
        public IActionResult verifyvisit(
            int spotid,
            double livelat,
            double livelong,
            int date,
            int time,
            string feedstatus)
        {
            try
            {
                int? userid = HttpContext.Session.GetInt32("uid");

                if (userid == null)
                {
                    TempData["msg"] = "Please login first";

                    return RedirectToAction(
                        "spotview_pagload",
                        new { spotid = spotid }
                    );
                }

                // Get destination details
                Tourspotcls spot = dbobj.spotview(spotid);

                double spotlat = spot.latitude;
                double spotlong = spot.longitude;

                // Calculate distance
                double distance = CalculateDistance(
                    livelat,
                    livelong,
                    spotlat,
                    spotlong
                );

                // Allow verification within 500 meters
                if (distance <= 500)
                {
                    string resp = dbobj.markvisited(
                        userid.Value,
                        spotid
                        
                    );
                    string resp1 = dbobj.visited(
                       userid.Value,
                       spotid,
                       date,
                       time, 
                       feedstatus);
                    TempData["msg"] = resp1;
                    return RedirectToAction(
                "spotview_pagload",
                new
                {
                    spotid = spotid,
                    visitmsg = "Visit verified successfully. You can now give feedback."
                });
                }
                // else
                // {
                //     return RedirectToAction(
                //"spotview_pagload",
                //new
                //{
                //    spotid = spotid,
                //    visitmsg = "You are too far from the destination. Please reach the destination and try again."
                //});
                // }
                else
                {
                    return RedirectToAction(
                        "spotview_pagload",
                        new
                        {
                            spotid = spotid,
                            visitmsg = "You are too far. Distance = "
                                       + distance.ToString("0.00")
                                       + " meters"
                        });
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }

            return RedirectToAction(
                "spotview_pagload",
                new { spotid = spotid }
            );
        }

    }
}
