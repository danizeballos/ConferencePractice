using Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ConferenceDbContext : DbContext
    {
        #region Fields & Properties

        public DbSet<Assistant> Assistants { get; set; }
        public DbSet<Conference> Conferences { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Participant> Participans { get; set; }

        #endregion



        #region Constructors

        public ConferenceDbContext() : base("connectionstring")
        {
            //Database.SetInitializer<ConferenceDbContext>(new DropCreateDatabaseAlways<ConferenceDbContext>());
            Database.SetInitializer(new CreateDatabaseIfNotExists<ConferenceDbContext>());
            //Database.SetInitializer<ConferenceDbContext>(null);
        }

        #endregion


        #region Others

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Assistant>().HasKey(k => k.Id);
            modelBuilder.Entity<Assistant>().ToTable("Assistant");

            modelBuilder.Entity<Conference>().HasKey(k => k.Id);
            modelBuilder.Entity<Conference>().ToTable("Conference");

            modelBuilder.Entity<Contact>().HasKey(k => k.Id);
            modelBuilder.Entity<Contact>().ToTable("Contact");

            modelBuilder.Entity<Participant>().HasKey(k => k.Id);
            modelBuilder.Entity<Participant>()
                .Property(k => k.DocumentNumber).HasMaxLength(20);
            modelBuilder.Entity<Participant>().ToTable("Participant");

            //modelBuilder.Entity<Student>().Map(m =>
            //{
            //    m.Properties(p => new { p.StudentId, p.StudentName });
            //    m.ToTable("StudentInfo");
            //}).Map(m => {
            //    m.Properties(p => new { p.StudentId, p.Height, p.Weight, p.Photo, p.DateOfBirth });
            //    m.ToTable("StudentInfoDetail");
            //});

            //modelBuilder.Entity<Standard>().ToTable("StandardInfo");
        }

        #endregion
    }
}
