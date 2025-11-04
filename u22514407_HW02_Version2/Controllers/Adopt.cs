using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u22514407_HW02_Version2.Database;

namespace u22514407_HW02_Version2.Controllers
{
    public class AdoptController : Controller
    {
        // GET: Show adoption page for a specific pet
        public ActionResult Index(int id)  // id = PetId
        {
            using (var db = new RescuePetDatabase())
            {
                try
                {
                    // EAGER LOADING: Load pet with user data in single query
                    var pet = db.Pets
                        .Where(p => p.PetId == id)
                        .Join(db.Users, p => p.PostedByUserId, u => u.UserId, (p, u) => new
                        {
                            Pet = p,
                            PostedByName = u.FirstName + " " + u.LastName
                        })
                        .FirstOrDefault();

                    if (pet == null)
                    {
                        ViewBag.Error = "Pet not found!";
                        return View();
                    }

                    ViewBag.Pet = pet.Pet;
                    ViewBag.PostedByName = pet.PostedByName;

                    // Get users for adoption form dropdown
                    var users = db.Users.Select(u => new {
                        UserId = u.UserId,
                        FullName = u.FirstName + " " + u.LastName,
                        PhoneNumber = u.PhoneNumber
                    }).ToList();

                    ViewBag.Users = users;
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Error loading pet: " + ex.Message;
                }
            }

            return View();
        }

        // POST: Handle adoption form submission
        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            try
            {
                int petId = Convert.ToInt32(form["PetId"]);
                int adoptedByUserId = Convert.ToInt32(form["AdoptedByUserId"]);

                using (var db = new RescuePetDatabase())
                {
                    // Create new adoption record
                    var adoption = new Adoption
                    {
                        PetId = petId,
                        AdoptedByUserId = adoptedByUserId,
                        AdoptionDate = DateTime.Now
                    };

                    // Update pet status to "Adopted"
                    var pet = db.Pets.Find(petId);
                    if (pet != null)
                    {
                        pet.Status = "Adopted";
                    }

                    // Save to database
                    db.Adoptions.Add(adoption);
                    db.SaveChanges();

                    ViewBag.SuccessMessage = "Adoption successful! Thank you for giving a pet a loving home!";

                    // Redirect to home page after successful adoption
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error processing adoption: " + ex.Message;
                return Index(Convert.ToInt32(form["PetId"])); // Reload the page
            }
        }
    }
}