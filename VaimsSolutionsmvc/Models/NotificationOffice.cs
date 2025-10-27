using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace VaimsSolutionsmvc.Models
{
    public class NotificationOffice
    {
        public string vaofficeid { get; set; }
        public string userid { get; set; }
        public string notificationtoken { get; set; }
        
    }
}