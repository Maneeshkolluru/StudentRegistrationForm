using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace StudentRegistrationForm.Models
{
    public class Context :DbContext
    {
        public Context() : base("StudentRegistrationForm")
        {

        }
        public DbSet<Register> RegisterForm { get; set; }
        public DbSet<TblClass> Class { get; set; }
        public DbSet<TblSubjects> Subjects { get; set; }
        public DbSet<TblMarks> Marks { get; set; }
    }
}