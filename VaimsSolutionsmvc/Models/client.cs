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
    [Table("client")]
    public class client
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string clientgroup { get; set; }
        public string client_type { get; set; }
        public string ledgername { get; set; }
        public string firstname { get; set; }
        public string middlename { get; set; }
        public string lastname { get; set; }
        [DisplayName("Father Name")]
        public string fathername { get; set; }
        [DisplayName("Gender")]
        public string gender { get; set; }
        [DisplayName("Group Same as Client")]
        public string isgroupsame { get; set; }
        [DisplayName("DOB")]
        public DateTime? dob { get; set; }
        [DisplayName("Email")]
        [DataType(DataType.EmailAddress)]
        public string email { get; set; }
        [DisplayName("Address")]
        [DataType(DataType.MultilineText)]
        public string address { get; set; }
        [DisplayName("City")]
        public string city { get; set; }
        [DisplayName("State")]
        public string state { get; set; }
        public string pincode { get; set; }
        public string country { get; set; }
        public string phone { get; set; }
        public string panno { get; set; }
        public string clientuserid { get; set; }
        public string password { get; set; }
        public int? filestart { get; set; }
        public string fileno { get; set; }
        public int userid { get; set; }
        public string status { get; set; }
        public string fullname { get; set; }
        public decimal opbal { get; set; }
        public string optype { get; set; }
        public string outstandingstatus { get; set; }
        public string followstatus { get; set; }
        public int? clientincharge { get; set; }
        public string tokenaccess { get; set; }
        public string notificationtokenaccess { get; set; }
        public string clientcategory { get; set; }
        public string autobilling { get; set; }
        public string notification { get; set; }
        public string showledger { get; set; }
    }
    public class ClientServiceData
    {
        public string servicetypename { get; set; }
    }
    [Table("client_document")]
    public class clientdocument
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int clientid { get; set; }
        public string documentname { get; set; }
        public string uploadedby { get; set; }
        public string image { get; set; }
        public string remarks { get; set; }
        public int? userid { get; set; }
        public DateTime created_date { get; set; }
        [NotMapped]
        public string vaofficeid { get; set; }
        [NotMapped]
        public string clientuserid { get; set; }
        [NotMapped]
        public string tokenaccess { get; set; }
    }
    [Table("servicedocumentupload")]
    public class ServiceDocumentUpload
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int clientid { get; set; }
        public string servicename { get; set; }
        public string file { get; set; }
        public string supportingdocument { get; set; }
        public string fy { get; set; }
    }
    public class Reportclient
    {
        public int id { get; set; }
        public string clientgroup { get; set; }
        public string client_type { get; set; }
        public string ledgername { get; set; }
        public string firstname { get; set; }
        public string middlename { get; set; }
        public string lastname { get; set; }
        [DisplayName("Father Name")]
        public string fathername { get; set; }
        [DisplayName("Gender")]
        public string gender { get; set; }
        [DisplayName("Group Same as Client")]
        public string isgroupsame { get; set; }
        [DisplayName("DOB")]
        public DateTime? dob { get; set; }
        [DisplayName("Email")]
        [DataType(DataType.EmailAddress)]
        public string email { get; set; }
        [DisplayName("Address")]
        [DataType(DataType.MultilineText)]
        public string address { get; set; }
        [DisplayName("City")]
        public string city { get; set; }
        [DisplayName("State")]
        public string state { get; set; }
        public string pincode { get; set; }
        public string country { get; set; }
        public string phone { get; set; }
        public string panno { get; set; }
        public string clientuserid { get; set; }
        public string password { get; set; }
        public int? filestart { get; set; }
        public string fileno { get; set; }
        public int userid { get; set; }
        public string status { get; set; }
        public string fullname { get; set; }
        public decimal opbal { get; set; }
        public string optype { get; set; }
        public string outstandingstatus { get; set; }
        public string followstatus { get; set; }
        public int? clientincharge { get; set; }
        public string gstno { get; set; }
        public string totalservice { get; set; }
        public Decimal? closingamt { get; set; }
    }
}