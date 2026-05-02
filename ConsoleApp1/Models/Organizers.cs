using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Organizers
    {
        public int OrganizersId { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public bool IsVerified { get; set; }
        
        public Profiles Orgainiezprofile { get; set; }
        public ICollection<Events> Events { get; set; }
        [ForeignKey("ProfilesId")]
        public int ProfilesId { get; set; }
       
    }
}
