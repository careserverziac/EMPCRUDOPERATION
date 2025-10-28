using System.Linq;
using System.Net;
using System.Web.Mvc;
using EmployeeApp.Models;
using EmployeeCRUDMVC.Models;

namespace EmployeeApp.Controllers
{
    public class EmployeesController : Controller
    {
        private EmployeeDBContext db = new EmployeeDBContext();

        // READ: Show all employees
        public ActionResult Index()
        {
            var employees = db.Employees.ToList();
            return View(employees);
        }

        // CREATE: Show form
        public ActionResult Create()
        {
            return View();
        }

        // CREATE: Save new employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Employee emp)
        {
            if (ModelState.IsValid)
            {
                db.Employees.Add(emp);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(emp);
        }

        // EDIT: Show form
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var emp = db.Employees.Find(id);
            if (emp == null)
                return HttpNotFound();

            return View(emp);
        }

        // EDIT: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                db.Entry(emp).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(emp);
        }


        // GET: Employees/Delete/5
        public ActionResult Delete(int id)
        {
            var emp = db.Employees.Find(id);
            if (emp == null)
                return HttpNotFound();

            return View(emp);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var emp = db.Employees.Find(id);
            if (emp != null)
            {
                db.Employees.Remove(emp);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
