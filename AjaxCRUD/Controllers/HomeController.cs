using System.Linq;
using System.Net;
using System.Web.Mvc;
using AjaxCRUD.Data;
using AjaxCRUD.Models;

namespace AjaxCRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentDataEntities _db = new StudentDataEntities();

        [HttpGet]
        public ActionResult Index()
        {
            var departments = _db.tbldepartments.OrderBy(d => d.DepartmentName).ToList();
            ViewBag.ListOfDepartment = new SelectList(departments, "DepartmentID", "DepartmentName");
            return View();
        }

        [HttpGet]
        public JsonResult GetStudentList()
        {
            return Json(ActiveStudents().OrderBy(s => s.StudentID).ToList(), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetStudentById(int studentId)
        {
            var student = ActiveStudents().SingleOrDefault(s => s.StudentID == studentId);
            if (student == null)
            {
                return Error(HttpStatusCode.NotFound, "This student no longer exists.");
            }

            return Json(student, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveDataInDatabase(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var messages = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Error(HttpStatusCode.BadRequest, string.Join(" ", messages));
            }

            if (model.DepartmentID != null && !_db.tbldepartments.Any(d => d.DepartmentID == model.DepartmentID))
            {
                return Error(HttpStatusCode.BadRequest, "This department no longer exists.");
            }

            tblStudent student;
            if (model.StudentID > 0)
            {
                student = FindActive(model.StudentID);
                if (student == null)
                {
                    return Error(HttpStatusCode.NotFound, "This student no longer exists.");
                }
            }
            else
            {
                student = new tblStudent { IsDeleted = false };
                _db.tblStudents.Add(student);
            }

            student.StudentName = model.StudentName;
            student.Email = model.Email;
            student.DepartmentID = model.DepartmentID;
            _db.SaveChanges();

            return Json(true);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteStudentRecord(int studentId)
        {
            var student = FindActive(studentId);
            if (student == null)
            {
                return Error(HttpStatusCode.NotFound, "This student no longer exists.");
            }

            // Students are only marked as deleted, so the record can be brought back.
            student.IsDeleted = true;
            _db.SaveChanges();

            return Json(true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }

            base.Dispose(disposing);
        }

        private tblStudent FindActive(int studentId)
        {
            return _db.tblStudents.SingleOrDefault(s => s.IsDeleted == false && s.StudentID == studentId);
        }

        private IQueryable<StudentViewModel> ActiveStudents()
        {
            return _db.tblStudents
                .Where(s => s.IsDeleted == false)
                .Select(s => new StudentViewModel
                {
                    StudentID = s.StudentID,
                    StudentName = s.StudentName,
                    Email = s.Email,
                    DepartmentID = s.DepartmentID,
                    DepartmentName = s.tbldepartment.DepartmentName
                });
        }

        private JsonResult Error(HttpStatusCode status, string message)
        {
            Response.StatusCode = (int)status;
            Response.TrySkipIisCustomErrors = true;
            return Json(new { message }, JsonRequestBehavior.AllowGet);
        }
    }
}
