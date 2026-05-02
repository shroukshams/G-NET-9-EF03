using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Attendees
    {
        
      [Key]  public int AttendeeId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        public ICollection<Registrations> Registrations { get; set; }
        public ICollection<Events> Events { get; set; }
        public Badges Badge { get; set; }
    }
}

