using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using u22514407_HW02_Version2.Models;
using System.Data.Entity;


namespace u22514407_HW02_Version2.Database
{
    public class RescuePetDatabase : DbContext
    {
        public RescuePetDatabase() : base("name=RescuePetConnection")
        {
        }

        // These will represent your database tables
        public DbSet<User> Users { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Adoption> Adoptions { get; set; }
        public DbSet<Donation> Donations { get; set; }
    }

    // User class matching your database table
    public class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
    }

    // Pet class matching your database table
    public class Pet
    {
        public int PetId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Weight { get; set; }
        public string Gender { get; set; }
        public string PetStory { get; set; }
        public string Status { get; set; }
        public int PostedByUserId { get; set; }

        // ADD THIS FOR IMAGE STORAGE
        public string ImageData { get; set; } // Base64 string
        public string ImageMimeType { get; set; } // e.g., "image/jpeg"
    }
    // Adoption class matching your database table
    public class Adoption
    {
        public int AdoptionId { get; set; }
        public int PetId { get; set; }
        public int AdoptedByUserId { get; set; }
        public DateTime AdoptionDate { get; set; }
    }

    // Donation class matching your database table
    public class Donation
    {
        public int DonationId { get; set; }
        public int DonatedByUserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonationDate { get; set; }
    }
}