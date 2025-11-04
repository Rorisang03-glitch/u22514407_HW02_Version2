using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u22514407_HW02_Version2.Database;

namespace u22514407_HW02_Version2.Controllers
{
    public class PostController : Controller
    {
        // GET: Show the form
        public ActionResult Index()
        {
            using (var db = new RescuePetDatabase())
            {
                // Get users for dropdown
                var users = db.Users.Select(u => new {
                    UserId = u.UserId,
                    FullName = u.FirstName + " " + u.LastName,
                    PhoneNumber = u.PhoneNumber
                }).ToList();

                ViewBag.Users = users;
            }

            return View();
        }

        // POST: Handle form submission
        [HttpPost]
        public ActionResult Index(FormCollection form, HttpPostedFileBase PetImage)
        {
            try
            {
                using (var db = new RescuePetDatabase())
                {
                    // Create new pet from form data
                    var newPet = new Pet
                    {
                        Name = form["PetName"],
                        Age = Convert.ToInt32(form["Age"]),
                        Weight = Convert.ToDecimal(form["Weight"]),
                        Gender = form["Gender"],
                        PetStory = form["PetStory"],
                        Status = "Available",
                        PostedByUserId = Convert.ToInt32(form["PostedByUserId"]),
                        ImageData = null,
                        ImageMimeType = null
                    };

                    // Handle image upload
                    if (PetImage != null && PetImage.ContentLength > 0)
                    {
                        // Convert image to Base64
                        byte[] imageData = new byte[PetImage.ContentLength];
                        PetImage.InputStream.Read(imageData, 0, PetImage.ContentLength);
                        string base64String = Convert.ToBase64String(imageData);

                        newPet.ImageData = base64String;
                        newPet.ImageMimeType = PetImage.ContentType;
                    }

                    // Save to database
                    db.Pets.Add(newPet);
                    db.SaveChanges();

                    ViewBag.SuccessMessage = "Pet posted successfully!";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error posting pet: " + ex.Message;
            }

            // Reload the form
            return Index();
        }

    }
}