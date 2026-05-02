using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Profiles
    {
        [Key]
    
        public int OrganizerID { get; set; }
        public string Biography { get; set; }
        public string WebsiteUrl { get; set; }
        public string LogoUrl { get; set; }
        public Organizers ProfileOrganizers { get; set; }
    }
}

