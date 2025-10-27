using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace VaimsSolutionsmvc.Models
{
    public class Notification
    {
        public string vaofficeid { get; set; }
        public string clientuserid { get; set; }
        public string notificationtoken { get; set; }
        
    }
    public class ReportNotification
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string date { get; set; }

    }
    [Table("notification")]
    public class NotificationData
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string name { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
    }
}