using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u22514407_HW02_Version2.Database;


namespace u22514407_HW02_Version2.Controllers
{
    public class PetsController : Controller
    {
        public ActionResult Index(string type = "", string breed = "", string location = "")
        {
            using (var db = new RescuePetDatabase())
            {
                try
                {
                    // Get filter values for dropdowns
                    ViewBag.Types = new List<string> { "Dog", "Cat", "Rabbit" };
                    ViewBag.Breeds = new List<string> { "Spaniel", "Labrador", "Siamese", "Persian", "Dutch" };
                    ViewBag.Locations = new List<string> { "Gauteng", "Western Cape", "KwaZulu-Natal" };

                    // Start with all available pets
                    var petsQuery = db.Pets
                        .Where(p => p.Status == "Available")
                        .Join(db.Users, p => p.PostedByUserId, u => u.UserId, (p, u) => new
                        {
                            Pet = p,
                            PostedByName = u.FirstName + " " + u.LastName
                        })
                        .AsQueryable();

                    // Apply filters if provided
                    if (!string.IsNullOrEmpty(type))
                    {
                        // For now, we'll filter by type in the pet story or name
                        // In a real app, you'd have a Type field in the Pets table
                        petsQuery = petsQuery.Where(p => p.Pet.PetStory.ToLower().Contains(type.ToLower()) ||
                                                         p.Pet.Name.ToLower().Contains(type.ToLower()));
                    }

                    if (!string.IsNullOrEmpty(breed))
                    {
                        petsQuery = petsQuery.Where(p => p.Pet.PetStory.ToLower().Contains(breed.ToLower()) ||
                                                         p.Pet.Name.ToLower().Contains(breed.ToLower()));
                    }

                    if (!string.IsNullOrEmpty(location))
                    {
                        petsQuery = petsQuery.Where(p => p.Pet.PetStory.ToLower().Contains(location.ToLower()) ||
                                                         p.Pet.Name.ToLower().Contains(location.ToLower()));
                    }

                    var pets = petsQuery.ToList();

                    ViewBag.Pets = pets;
                    ViewBag.SelectedType = type;
                    ViewBag.SelectedBreed = breed;
                    ViewBag.SelectedLocation = location;
                }
                catch (Exception ex)
                {
                    ViewBag.Pets = new List<object>();
                    ViewBag.Error = "Error loading pets: " + ex.Message;
                }
            }

            return View();
        }
    }
}