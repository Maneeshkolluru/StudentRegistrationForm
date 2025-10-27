using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentRegistrationForm.Models
{
    public class TblMarks
    {
        [Key]
        public int SerialNo { get; set; }
        public int StuID { get; set; }
        public int ClassID { get; set; }
        public int SubjectID { get; set; }
        public int Marks { get; set; }
    }
}