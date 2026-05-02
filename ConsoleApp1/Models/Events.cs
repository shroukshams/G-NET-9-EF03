using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Events
    {
        public int EventsId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxAttendees { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
        [ForeignKey("Organizer")]
        public int OrganizerID { get; set; }
       // public int ParentEvenID { get; set; }
        public ICollection<Attendees> Attendees { get; set; }
        public ICollection<Registrations> Registrations { get; set; }
        public Organizers Organizer { get; set; }
      //  public Events Sessions { get; set; }

    }
}