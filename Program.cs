using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ef_1
{
    public class Student
    {
        [Key]
        public int ID { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public int Dep_Id { get; set; }
        public Department Department { get; set; }
        public ICollection<Stud_Course> Stud_Courses { get; set; }
    }

    public class Course
    {
        [Key]
        public int ID { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Top_ID { get; set; }
        public Topic Topic { get; set; }
        public ICollection<Stud_Course> Stud_Courses { get; set; }
        public ICollection<Course_Inst> Course_Insts { get; set; }
    }

    public class Topic
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public ICollection<Course> Courses { get; set; }
    }

    public class Course_Inst
    {
        public int Inst_ID { get; set; }
        public int Course_ID { get; set; }
        public string Evaluate { get; set; }
        public Instructor Instructor { get; set; }
        public Course Course { get; set; }
    }

    public class Stud_Course
    {
        public int Stud_ID { get; set; }
        public int Course_ID { get; set; }
        public double Grade { get; set; }
        public Student Student { get; set; }
        public Course Course { get; set; }
    }

    public class Department
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public int Ins_ID { get; set; }
        public DateTime HiringDate { get; set; }
        public ICollection<Student> Students { get; set; }
        public ICollection<Instructor> Instructors { get; set; }
    }

    public class Instructor
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Adress { get; set; }
        public decimal HourRate { get; set; }
        public decimal Bouns { get; set; }
        public int Dept_ID { get; set; }
        public Department Department { get; set; }
        public ICollection<Course_Inst> Course_Insts { get; set; }
    }

    public class ItiContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Course_Inst> Course_Insts { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=NOURHAN;Database=ItiDb;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Stud_Course>()
                .HasKey(sc => new { sc.Stud_ID, sc.Course_ID });

            modelBuilder.Entity<Course_Inst>()
                .HasKey(ci => new { ci.Inst_ID, ci.Course_ID });

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.Dep_Id);

            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.Dept_ID);

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Topic)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.Top_ID);

            modelBuilder.Entity<Stud_Course>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.Stud_Courses)
                .HasForeignKey(sc => sc.Stud_ID);

            modelBuilder.Entity<Stud_Course>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.Stud_Courses)
                .HasForeignKey(sc => sc.Course_ID);

            modelBuilder.Entity<Course_Inst>()
                .HasOne(ci => ci.Instructor)
                .WithMany(i => i.Course_Insts)
                .HasForeignKey(ci => ci.Inst_ID);

            modelBuilder.Entity<Course_Inst>()
                .HasOne(ci => ci.Course)
                .WithMany(c => c.Course_Insts)
                .HasForeignKey(ci => ci.Course_ID);
        }
    }

    class Program
    {
        static void Main()
        {
            using var db = new ItiContext();

            var dept = new Department
            {
                Name = "CS",
                HiringDate = DateTime.Now
            };
            db.Departments.Add(dept);

            var inst = new Instructor
            {
                Name = "Dr. Ahmed",
                Salary = 10000,
                Adress = "Cairo",
                HourRate = 200,
                Bouns = 500,
                Department = dept
            };
            db.Instructors.Add(inst);

            var topic = new Topic
            {
                Name = "Programming"
            };
            db.Topics.Add(topic);

            var course = new Course
            {
                Duration = 60,
                Name = "OOP",
                Description = "OOP principles",
                Topic = topic
            };
            db.Courses.Add(course);

            var st = new Student
            {
                FName = "Mona",
                LName = "Ali",
                Address = "Cairo",
                Age = 21,
                Department = dept
            };
            db.Students.Add(st);

            var courseInst = new Course_Inst
            {
                Instructor = inst,
                Course = course,
                Evaluate = "A+"
            };
            db.Course_Insts.Add(courseInst);

            db.SaveChanges();

            Console.WriteLine("DONE");
        }
    }
}
