using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;

namespace VaimsSolutionsmvc.Models
{
    [Table("employee")]
    public class Employee 
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int manualid { get; set; }
        [DisplayName("Employee Name")]
        public string name { get; set; }
        public int designation { get; set; }
        [DisplayName("Gender")]
        public string gender { get; set; }
        [MaxLength(250)]
        [DisplayName("Present Address")]
        public string address { get; set; }
        public DateTime? dob { get; set; }
        [DisplayName("Mobile")]
        public string mobile { get; set; }
        [DisplayName("Email")]
        public string email { get; set; }
        public string username { get; set; }
        public int userid { get; set; }
        [DisplayName("Father's Name")]
        public string fathername { get; set; }
        [DisplayName("Qualification")]
        public string qualification { get; set; }
        [DisplayName("Experience")]
        public string experience { get; set; }
        [DisplayName("Experience Remarks")]
        public string expremarks { get; set; }
        [DisplayName("Photo Attachment")]
        public string photo { get; set; }
        [DisplayName("Resume Attachment")]
        public string resume { get; set; }
        [DisplayName("Document Attachment")]
        public string document { get; set; }
        [DisplayName("Date Of Joining")]
        public DateTime? dateofjoining { get; set; }
        [DisplayName("Date Of Resignation")]
        public DateTime? dateofresignation { get; set; }
        [DisplayName("Resignation Remarks")]
        public string resignationreason { get; set; }
        [DisplayName("Salary/Stripend")]
        public Decimal? salary { get; set; }
        [DisplayName("Notice Period")]
        public string noticeperiod { get; set; }
        [DisplayName("Terms & Condition")]
        public string termcond { get; set; }
        [DisplayName("Remarks")]
        public string remarks { get; set; }
        private DateTime _fdate = DateTime.UtcNow.AddHours(5.5);
        [Display(Name = "Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public string status { get; set; }       
    }
}