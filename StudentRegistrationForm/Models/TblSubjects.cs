using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentRegistrationForm.Models
{
    public class TblSubjects
    {
        [Key]
        public int SubID { get; set; }
        
        public int ClassID { get; set; }
        public TblClass ClassTbl { get; set; }


        public string SubName { get; set; }
        public int MinMarks { get; set; }
        public int MaxMarks { get; set; }
    }
}