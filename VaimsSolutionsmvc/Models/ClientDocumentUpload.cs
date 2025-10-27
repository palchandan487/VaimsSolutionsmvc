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
    public class ClientDocumentUpload
    {
        public int id { get; set; }
        [DisplayName("Client Name")]
        public int clientid { get; set; }
        public string vaofficeid { get; set; }

        [DisplayName("Document Name")]
        public string documentname { get; set; }
        [DisplayName("Product Name")]
        public String file { get; set; }
        
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        [NotMapped]
        public string clientuserid { get; set; }
        [NotMapped]
        public string tokenaccess { get; set; }

    }
  
}