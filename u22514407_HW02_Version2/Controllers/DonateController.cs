using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u22514407_HW02_Version2.Database;

namespace u22514407_HW02_Version2.Controllers
{
    public class DonateController : Controller
    {
        // GET: Show donation page
        public ActionResult Index()
        {
            using (var db = new RescuePetDatabase())
            {
                try
                {
                    // Get users for dropdown
                    var users = db.Users.Select(u => new {
                        UserId = u.UserId,
                        FullName = u.FirstName + " " + u.LastName,
                        PhoneNumber = u.PhoneNumber
                    }).ToList();

                    ViewBag.Users = users;

                    // Get donation statistics
                    var totalDonations = db.Donations.Sum(d => (decimal?)d.Amount) ?? 0;
                    var goal = 10000.00m; // R10,000 goal
                    var progressPercentage = (int)((totalDonations / goal) * 100);
                    var remaining = goal - totalDonations;

                    ViewBag.TotalDonations = totalDonations;
                    ViewBag.Goal = goal;
                    ViewBag.ProgressPercentage = progressPercentage;
                    ViewBag.Remaining = remaining;
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Error loading donations: " + ex.Message;
                }
            }

            return View();
        }

        // POST: Handle donation form submission
        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            try
            {
                using (var db = new RescuePetDatabase())
                {
                    // Create new donation from form data
                    var newDonation = new Donation
                    {
                        DonatedByUserId = Convert.ToInt32(form["DonatedByUserId"]),
                        Amount = Convert.ToDecimal(form["Amount"]),
                        DonationDate = DateTime.Now
                    };

                    // Save to database
                    db.Donations.Add(newDonation);
                    db.SaveChanges();

                    ViewBag.SuccessMessage = "Thank you for your donation of R" + newDonation.Amount + "!";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error processing donation: " + ex.Message;
            }

            // Reload the page with updated stats
            return Index();
        }
    }
}