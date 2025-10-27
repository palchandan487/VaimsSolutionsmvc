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
    //[Table("attendancemobile")]
    //public class Attendance
    //{
    //    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //    public int id { get; set; }
    //    [DisplayName("Employee ID")]
    //    public int employeeid { get; set; }
    //    [DisplayName("In Time")]
    //    public DateTime intime { get; set; }
    //    [DisplayName("location In")]
    //    public string locationin { get; set; }
    //    [DisplayName("Out Time")]
    //    public DateTime outtime { get; set; }
    //    [DisplayName("Location Out")]
    //    public string locationout { get; set; }
    //    [DisplayName("Image In")]
    //    public string imagein { get; set; }
    //    [DisplayName("Image Out")]
    //    public string imageout { get; set; }
    //    public string latitude { get; set; }
    //    public string longitude { get; set; }

    //    [NotMapped]
    //    public string shifttime1 { get; set; }
    //    [NotMapped]
    //    public string shifttime2 { get; set; }
    //    [NotMapped]
    //    public Boolean checkvalue { get; set; }

    //    private DateTime _fdate = DateTime.Now;
    //    [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
    //    public DateTime created_date
    //    {
    //        get { return _fdate; }
    //        set { _fdate = value; }
    //    }
    //    [NotMapped]
    //    [DisplayName("Office ID")]
    //    public string vaofficeid { get; set; }
    //    [NotMapped]
    //    public string tokenaccess { get; set; }
    //    [NotMapped]
    //    public int userid { get; set; }
    //}
    [Table("attendance")]
    public class Attendance
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required(ErrorMessage = "Employee ID is required.!")]
        [DisplayName("Employee ID")]
        public int employeeid { get; set; }
        [DisplayName("Date")]
        [Required(ErrorMessage = "Date is required.!")]
        public DateTime date { get; set; }
        [DisplayName("Present")]
        public string present { get; set; }
        [DisplayName("Absent")]
        public string absent { get; set; }
        [DisplayName("Leave")]
        public string leave1 { get; set; }
        [DisplayName("Half Day")]
        public string halfday { get; set; }
        public string paid { get; set; }
        public string unpaid { get; set; }
        public string ip { get; set; }
        public string latitude { get; set; }
        public string photo { get; set; }
        public string longitude { get; set; }
        public string locationin { get; set; }
        public string client { get; set; }
        public string visit { get; set; }
        public string outs { get; set; }
        public string photoout { get; set; }
        public string locationout { get; set; }
        public string longitudeout { get; set; }
        public string latitudeout { get; set; }
        public string ipout { get; set; }
        public string remarks { get; set; }
        public DateTime? intime { get; set; }
        public DateTime? outtime { get; set; }
        public string finacialyear { get; set; }
        public int? userid { get; set; }
        [NotMapped]
        public string name { get; set; }

        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        [NotMapped]
        [DisplayName("Office ID")]
        public string vaofficeid { get; set; }
        [NotMapped]
        public string tokenaccess { get; set; }
    }
    public class ReportAttendance
    {
        public int id { get; set; }
        [DisplayName("Employee ID")]
        public string employeeid { get; set; }
        [DisplayName("Name")]
        public string name { get; set; }
        [DisplayName("Department")]
        public string department { get; set; }
        [DisplayName("Designation")]
        public string designation { get; set; }
        [DisplayName("Mobile")]
        public string mobile { get; set; }
        [DisplayName("In Time")]
        public DateTime? intime { get; set; }
        [DisplayName("location In")]
        public string locationin { get; set; }
        [DisplayName("Out Time")]
        public DateTime? outtime { get; set; }
        [DisplayName("Location Out")]
        public string locationout { get; set; }
        [DisplayName("Image In")]
        public string imagein { get; set; }
        [DisplayName("Image Out")]
        public string imageout { get; set; }
        [DisplayName("In Time")]
        public DateTime? intime1 { get; set; }
        [DisplayName("Shift InTime")]
        public string shifttime1 { get; set; }
        [DisplayName("Shift OutTime")]
        public string shifttime2 { get; set; }
        public IEnumerable<SelectListItem> designationlist { get; set; }
        public IEnumerable<SelectListItem> departmentlist { get; set; }
    }

    public class ReportAttendanceMobile
    {
        public int days { get; set; }
        public string intime { get; set; }
        public string outtime { get; set; }
        public string status { get; set; }
        public string locationin { get; set; }
        public string locationout { get; set; }
    }
    public class ReportTodayAttendance
    {
        public int employeeid { get; set; }
        public string employeename { get; set; }
        public string intime { get; set; }
        public string outtime { get; set; }
        public string locationin { get; set; }
        public string locationout { get; set; }
    }

    public class ReportDateAttendance
    {
        public int id { get; set; }
        public int employeeid { get; set; }
        public string employeename { get; set; }
        public string intime { get; set; }
        public string outtime { get; set; }
        public string locationin { get; set; }
        public string locationout { get; set; }
        public string date { get; set; }
    }
    public class ReportAttendanceSummary
    {
        public int present { get; set; }
        public int absent { get; set; }
        public int leave { get; set; }
        public string hoursworked { get; set; }
        public int latedays { get; set; }
    }

    public class TimeDifference
    {
        public int hours { get; set; }
        public int minute { get; set; }
    }

}