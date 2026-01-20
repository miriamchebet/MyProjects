using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Admin
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string IDNo { get; set; }
        [Display(Name = "Profile Photo")]
        public byte[]? ProfilePhoto { get; set; }

        [NotMapped]
        [DisplayName("User Names")]
        public string FullNames
        {
            get { return FirstName + " " + LastName; }
        }

        //public string FullName { get; internal set; }
        //public bool IsActive { get; internal set; }

        //public object FullName { get; internal set; }

        public enum UserType
        {
            Admin = 1, Doctor, Patient
        }
    }
}
