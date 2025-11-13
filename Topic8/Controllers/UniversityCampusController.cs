using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Topic8.Models;

namespace Topic8.Controllers
{
    public class UniversityCampusController : Controller
    {
        private CampusDbContext db = new CampusDbContext();

        // GET: View all campuses
        public ActionResult Index()
        {
            return View(db.UniversityCampuses.ToList());
        }

        // GET: View details of a single campus (including associated student list)
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            // Load the campus and its associated students simultaneously (to avoid null reference caused by lazy loading)
            UniversityCampus universityCampus = db.UniversityCampuses
                .Include(c => c.Students) // Preload Students navigation property
                .FirstOrDefault(c => c.ID == id);
            if (universityCampus == null)
            {
                return HttpNotFound();
            }
            return View(universityCampus);
        }

        // GET: Create a new campus (navigate to form page)
        public ActionResult Create()
        {
            return View();
        }

        // POST: Submit create campus form (process data)
        [HttpPost]
        [ValidateAntiForgeryToken] // Prevent cross-site request forgery
        public ActionResult Create([Bind(Include = "ID,Name")] UniversityCampus universityCampus)
        {
            if (ModelState.IsValid) // Validate model data (e.g., required fields, length restrictions)
            {
                db.UniversityCampuses.Add(universityCampus);
                db.SaveChanges(); // Save to database
                return RedirectToAction("Index"); // Redirect back to campus list page
            }

            return View(universityCampus); // If validation fails, return to form page to display errors
        }

        // GET: Edit campus (navigate to form page, load existing data)
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UniversityCampus universityCampus = db.UniversityCampuses.Find(id);
            if (universityCampus == null)
            {
                return HttpNotFound();
            }
            return View(universityCampus);
        }

        // POST: Submit edit campus form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name")] UniversityCampus universityCampus)
        {
            if (ModelState.IsValid)
            {
                db.Entry(universityCampus).State = EntityState.Modified; // Mark as modified
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(universityCampus);
        }

        // GET: Delete campus (navigate to confirmation page)
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UniversityCampus universityCampus = db.UniversityCampuses.Find(id);
            if (universityCampus == null)
            {
                return HttpNotFound();
            }
            return View(universityCampus);
        }

        // POST: Confirm campus deletion (actually perform deletion)
        [HttpPost, ActionName("Delete")] // ActionName matches GET method to avoid routing conflicts
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            UniversityCampus universityCampus = db.UniversityCampuses.Find(id);
            db.UniversityCampuses.Remove(universityCampus);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Release database context resources
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}