using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCBasicApp.Models;
namespace MVCBasicApp.Controllers
{
    public class DBInsertController : Controller
    {

        MVCRegEntities dbobj = new MVCRegEntities();
        // GET: DBInsert
        public ActionResult insert_pageload()//add view 
        {
            return View();
        }
        public ActionResult insert_click(Insercls clsobj)//insert button click
        {
            if(ModelState.IsValid)
            {
                dbobj.sp_testtabinsert(clsobj.sname,clsobj.sage,clsobj.saddr);//get
                clsobj.msg = "Inserted";
                return View("insert_pageload",clsobj);
            }
            else
            {
                //ModelState.Clear();
                return View("insert_pageload", clsobj);
            }           
        }
    }
}