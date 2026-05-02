using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
   public class Registrations
    {
        public int RegistrationsId { get; set; }

        public int EventId { get; set; }
        public int AttendeeId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Note { get; set; }
        public int OrganizerID { get; set; }
        public int AttendeeID { get; set; }
        public Attendees Attendee { get; set; }
        public Events Event { get; set; }

    }
}