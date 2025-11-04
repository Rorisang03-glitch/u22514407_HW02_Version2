using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u22514407_HW02_Version2.Models
{
    public class Pet
    {
        public int PetId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Breed { get; set; }
        public string Location { get; set; }
        public int Age { get; set; }
        public decimal Weight { get; set; }
        public string Gender { get; set; }
        public string PetStory { get; set; }
        public string Status { get; set; } = "Available";
        public string ImagePath { get; set; }
        public int PostedByUserId { get; set; }
        public int? AdoptedByUserId { get; set; }
        public DateTime PostedDate { get; set; } = DateTime.Now;
    }
}