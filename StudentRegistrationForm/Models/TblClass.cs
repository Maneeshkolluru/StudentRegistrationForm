using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentRegistrationForm.Models
{
    public class TblClass
    {
        [Key]
        public int ClassID { get; set; }
        public string ClassName { get; set; }
      
    }
}