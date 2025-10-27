using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace VaimsSolutionsmvc.Models
{
    public class MobileUserLogin
    {
        [Required]
        [DisplayName("Office ID")]
        public string vaofficeid { get; set; }
        [Required]
        [DisplayName("User ID")]
        public string clientuserid { get; set; }
        [Required]
        [DisplayName("Password")]
        public string pass { get; set; }
    }
    public class UserLogin
    {
        [Required]
        [DisplayName("Office ID")]
        public string vaofficeid { get; set; }
        [Required]
        [DisplayName("User Name")]
        public string username { get; set; }
        [Required]
        [DisplayName("Password")]
        public string pass { get; set; }
    }
    public class ChangePassword
    {
        [Required]
        [DisplayName("Office ID")]
        public string vaofficeid { get; set; }
        [Required]
        [DisplayName("User ID")]
        public string clientuserid { get; set; }
        [Required]
        [DisplayName("Password")]
        public string oldpass { get; set; }
        [DisplayName("Password")]
        public string newpass { get; set; }
        [DisplayName("Tokenaccess")]
        public string tokenaccess { get; set; }
    }
}