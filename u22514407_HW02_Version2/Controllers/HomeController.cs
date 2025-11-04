using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using u22514407_HW02_Version2.Database;

namespace u22514407_HW02_Version2.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            using (var db = new RescuePetDatabase())
            {
                try
                {
                    // Get adopted pets count
                    var adoptedCount = db.Pets.Count(p => p.Status == "Adopted");

                    // Get adoption history
                    var adoptions = db.Adoptions
                        .Join(db.Users, a => a.AdoptedByUserId, u => u.UserId, (a, u) => new { a, u })
                        .Join(db.Pets, temp => temp.a.PetId, p => p.PetId, (temp, p) => new
                        {
                            UserName = temp.u.FirstName + " " + temp.u.LastName,
                            PetName = p.Name
                        })
                        .ToList();

                    ViewBag.AdoptedCount = adoptedCount;
                    ViewBag.Adoptions = adoptions;
                }
                catch (Exception ex)
                {
                    // If there's an error, show zeros/empty
                    ViewBag.AdoptedCount = 0;
                    ViewBag.Adoptions = new List<object>();
                    ViewBag.Error = "Database connection failed: " + ex.Message;
                }
            }

            return View();
        }
    }
}