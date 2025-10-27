using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentRegistrationForm.Models;

namespace StudentRegistrationForm.Controllers
{
    public class RegisterController : Controller
    {
        Context db = new Context();
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(Register r)
        {
            if (db.RegisterForm.Any(x => x.UserName == r.UserName))
            {
                ViewBag.Message = "User Name Already Exists";
                return View("Index", r);
            }
            else
            {
                db.RegisterForm.Add(r);
                db.SaveChanges();
            }

            return RedirectToAction("Login");
        }

        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(Register res)
        {

            if (db.RegisterForm.Any(x => x.UserName == res.UserName && x.Password == res.Password))
            {
                var stu = db.RegisterForm.FirstOrDefault(x => x.UserName == res.UserName);

                Session["StudentId"] = stu.ID;
                Session["Admin"] = stu.UserName;
                if (stu.UserName == "admin")
                {
                    return RedirectToAction("AllMarks");
                }
                else
                {
                    return RedirectToAction("Marks", "Register", new { id = stu.ID });
                }
            }
            ViewBag.Message = "Incorrect Password";
            return View();
        }
        public ActionResult AllMarks()
        {
            return View(db.Marks.ToList());
        }
        public ActionResult Marks(int id)
        {
            return View(db.Marks.Where(x => x.StuID == id).ToList());
        }
        [HttpGet]
        public ActionResult AddingMarks()
        {

            ViewBag.Message = db.Class.ToList<TblClass>();
            return View();
        }
        [HttpPost]
        public ActionResult AddingMarks(int? classid)//int? (nullable int) can handle null.
        {
            if(classid == 0 || classid == null)
            {
                ViewBag.Message = db.Class.ToList<TblClass>();
                ViewBag.Error = "Please select the class";
                return View();
            }
            Session["ClassId"] = classid;
            TempData["ClassSubjects"] = db.Subjects.Where(x => x.ClassID == classid).ToList();
          
            return RedirectToAction("EnteringMarks");
        }
        [HttpGet]
        public ActionResult EnteringMarks()
        {
            var subjects = TempData["ClassSubjects"] as List<TblSubjects>;

            if (subjects != null)
            {
                return View(subjects); 
            }

            return RedirectToAction("AddingMarks");
        }
        [HttpPost]
        public ActionResult SaveMarks(List<int> Marks, List<int> SubjectID, int ClassID, int StuID)
        {
            for (int i = 0; i < Marks.Count; i++)
            {
                var markEntry = new TblMarks
                {
                    StuID = StuID,
                    ClassID = ClassID,
                    SubjectID = SubjectID[i],
                    Marks = Marks[i]
                };

                db.Marks.Add(markEntry);
            }

            db.SaveChanges();

            return RedirectToAction("Marks",new { id = StuID });
        }


    }
}