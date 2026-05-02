using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1.Models

{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=G_NET_9_EF01;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



            
                        modelBuilder.Entity<Organizers>()
                            .HasMany(o => o.Events)
                            .WithOne(e => e.Organizer)
                            .HasForeignKey(e => e.OrganizerID)
                            .OnDelete(DeleteBehavior.Cascade);
            // Configure the self-referencing one-to-many relationship for Events (parent-child)
           // modelBuilder.Entity<Events>()
               // .HasMany(e => e.Sessions)
                //.WithOne(s => s.ParentEvent)
                //.HasForeignKey(s => s.ParentEventId)
                //.OnDelete(DeleteBehavior.Cascade);
            // Configure the one-to-one relationship between Attendees and Badges
            modelBuilder.Entity<Attendees>()
                .HasOne(a => a.Badge)
                .WithOne(b => b.Attendee)
                .HasForeignKey<Badges>(b => b.AttendeeID)
                .OnDelete(DeleteBehavior.Cascade);
            // Configure the many-to-many relationship between Events and Attendees via Registrations
            modelBuilder.Entity<Registrations>()
                .HasOne(r => r.Event)
                .WithMany(e => e.Registrations)
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Registrations>()
                .HasOne(r => r.Attendee)
                .WithMany(a => a.Registrations)
                .HasForeignKey(r => r.AttendeeId)
                .OnDelete(DeleteBehavior.Cascade);
            // Configure shadow properties for CreatedAt and LastModified
            modelBuilder.Entity<Events>()
                .Property<DateTime>("CreatedAt")
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Events>()
                .Property<DateTime>("LastModified")
                .ValueGeneratedOnAddOrUpdate()
            .HasDefaultValueSql("GETDATE()");
            // Configure owned type for Attendee's address
            //modelBuilder.Entity<Attendees>()
            //    .OwnsOne(a => a.Address, a =>
            //    {
            //        a.Property(ad => ad.Street).HasColumnName("Street");
            //        a.Property(ad => ad.City).HasColumnName("City");
            //        a.Property(ad => ad.Country).HasColumnName("Country");
            //        a.Property(ad => ad.PostalCode).HasColumnName("PostalCode");
            //    });

            // Configure the one-to-one relationship between Organizers and Profiles
            modelBuilder.Entity<Organizers>()
        .HasOne(o => o.Orgainiezprofile)
        .WithOne(p => p.ProfileOrganizers)
        .HasForeignKey<Organizers>(o => o.OrganizersId)
                .OnDelete(DeleteBehavior.Cascade);




        }










        public DbSet<Attendees> Attendees { get; set; }
        public DbSet<Events> Events { get; set; }
        public DbSet<Organizers> Organizers { get; set; }
        public DbSet<Profiles> Profiles { get; set; }
        public DbSet<Badges> Badges { get; set; }
        public DbSet<Registrations> Registrations { get; set; }

    }
}

