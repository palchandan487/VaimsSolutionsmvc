using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VaimsSolutionsmvc.Models
{
    [Table("employeeleave")]
    public class EmployeeLeave
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Mobile")]
        public int employeeid { get; set; }
        [DisplayName("Date From")]
        public DateTime datefrom { get; set; }
        [DisplayName("To")]
        public DateTime dateto { get; set; }
        [DisplayName("Leave Type")]
        public string leavetype { get; set; }
        [DisplayName("Status")]
        public string approvalstatus { get; set; }
        [DisplayName("Remarks")]
        public string remarks { get; set; }

        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        [NotMapped]
        public string vaofficeid { get; set; }
        [NotMapped]
        public int userid { get; set; }
        [NotMapped]
        public string tokenaccess { get; set; }
    }
    public class LeaveApproval
    {
        [DisplayName("Leave ID")]
        public int id { get; set; }
        [DisplayName("Employee ID")]
        public int employeeid { get; set; }
        [DisplayName("Name")]
        public string name { get; set; }
        [DisplayName("Designation")]
        public string designation { get; set; }
        [DisplayName("Mobile")]
        public string mobile { get; set; }
        [DisplayName("Date From")]
        public DateTime datefrom { get; set; }
        [DisplayName("To")]
        public DateTime dateto { get; set; }
        [DisplayName("Leave Type")]
        public string leavetype { get; set; }
        [DisplayName("Status")]
        public string approvalstatus { get; set; }
        [DisplayName("Photo")]
        public string photo { get; set; }
        [DisplayName("Remarks")]
        public string remarks { get; set; }
    }
    public class PendingLeave
    {
        [DisplayName("Leave ID")]
        public int id { get; set; }
        [DisplayName("Name")]
        public string name { get; set; }
        [DisplayName("Date From")]
        public DateTime datefrom { get; set; }
        [DisplayName("To")]
        public DateTime dateto { get; set; }
        [DisplayName("Status")]
        public string status { get; set; }
    }
    public class PendingLeaveAcceptance
    {
        public int id { get; set; }
        public string status { get; set; }

    }

}