using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentRegistrationForm.Models
{
    public class Register
    {
        public int ID { get; set; }
        [Required(ErrorMessage ="Name is Requeired")]
        public string Name { get; set; }

        [Required(ErrorMessage ="User Name is required")]
        [Display(Name ="User Name")]
        public string UserName { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage ="Required Password")]
        public string Password { get; set; }

        [Display(Name = "Conform Password")]
        [DataType(DataType.Password)]
        [Compare("Password")]

        public string ConformPassword { get; set; }
    }
}