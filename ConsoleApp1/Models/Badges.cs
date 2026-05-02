using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;
using ConsoleApp1.Models;
namespace ConsoleApp1.Models
{
    public class Badges
    {


        public int BadgesId { get; set; }
        //public int AttendeeId { get; set; }
        public string BadgeNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public string Tier { get; set; }
        public int AttendeeID { get; set; }
        public Attendees Attendee { get; set; }

    }
}
