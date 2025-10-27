using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VaimsSolutionsmvc.Models
{
    [Table("organization")]
    public class Organization
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required(ErrorMessage = "Organization Name is Required")]
        [Remote("doesOrganizationNameExist", "Organization", AdditionalFields = "id", HttpMethod = "POST", ErrorMessage = "Organzation Name Already Exists.")]
        [DisplayName("Organization Name")]
        public string organization { get; set; }
        [DisplayName("Address")]
        public string address { get; set; }
        [DisplayName("City")]
        public string city { get; set; }
        [DisplayName("State")]
        public string state { get; set; }
        [DisplayName("Pincode")]
        public string pincode { get; set; }
        [DisplayName("CIN No")]
        public string cinno { get; set; }
        [DisplayName("FRN No")]
        public string frnno { get; set; }
        [DisplayName("PAN No")]
        public string pan { get; set; }
        [DisplayName("Email")]
        public string email { get; set; }
        [DisplayName("Phone")]
        public string phone { get; set; }
        [DisplayName("Mobile")]
        public string mobile { get; set; }
        [DisplayName("Whatsapp")]
        public string whatsapp { get; set; }
        [DisplayName("Primary Bank Name")]
        public string primarybankname { get; set; }
        [DisplayName("Primary Account No")]
        public string primaryaccountno { get; set; }
        [DisplayName("Primary IFSC")]
        public string primaryifsc { get; set; }
        [DisplayName("Primary UPI")]
        public string primaryupiid { get; set; }
        [DisplayName("Primary Qrcode")]
        public string primaryqrcode { get; set; }
        [DisplayName("Secondary Bank Name")]
        public string secondarybankname { get; set; }
        [DisplayName("Secondary Account No")]
        public string secondaryaccountno { get; set; }
        [DisplayName("Secondary IFSC")]
        public string secondaryifsc { get; set; }
        [DisplayName("Secondary UPI")]
        public string secondaryupiid { get; set; }
        [DisplayName("Secondary Qrcode")]
        public string secondaryqrcode { get; set; }
        [DisplayName("Signatory 1")]
        public string signatory1 { get; set; }
        [DisplayName("Signatory Designation 1")]
        public string signatorydesignation1 { get; set; }
        [DisplayName("Signatory Sign 1")]
        public string signatorysign1 { get; set; }
        [DisplayName("Signatory 2")]
        public string signatory2 { get; set; }
        [DisplayName("Signatory Designation 2")]
        public string signatorydesignation2 { get; set; }
        [DisplayName("Signatory Sign 2")]
        public string signatorysign2 { get; set; }
        [DisplayName("Membership No 1")]
        public string membershipno1 { get; set; }
        [DisplayName("Membership No 2")]
        public string membershipno2 { get; set; }
        [DisplayName("GST Applicable")]
        public string gstapplicable { get; set; }
        [DisplayName("GST Registration Type")]
        public string gstregistrationtype { get; set; }
        [DisplayName("Cess Applicable")]
        public string cessapplicable { get; set; }
        [DisplayName("GST No")]
        public string gstno { get; set; }
        [DisplayName("Ledger")]
        public string ledger { get; set; }
        [DisplayName("Default Ledger")]
        public string defaultledger { get; set; }
        [DisplayName("Sac Code")]
        public string saccode { get; set; }
        [DisplayName("IGST")]
        public Decimal? igst { get; set; }
        [DisplayName("CGST")]
        public Decimal? cgst { get; set; }
        [DisplayName("SGST")]
        public Decimal? sgst { get; set; }
        [DisplayName("Cess")]
        public Decimal? cess { get; set; }
        
        [DisplayName("Logo")]
        public string logo { get; set; }
        [DisplayName("GST NotApplicable Heading1")]
        public string gstnotapplicableheading1 { get; set; }
        [DisplayName("GST NotApplicable Note1")]
        public string gstnotapplicablenote1 { get; set; }
        [DisplayName("GST Composition Heading1")]
        public string gstcompositionheading1 { get; set; }
        [DisplayName("GST Composition Note1")]
        public string gstcompositionnote1 { get; set; }
        [DisplayName("GST Regular Heading1")]
        public string gstregularheading1 { get; set; }
        [DisplayName("GST Regular Note1")]
        public string gstregularnote1 { get; set; }
        [DisplayName("Bill Sign")]
        public string billsign { get; set; }
        [DisplayName("Bill Bank Account No")]
        public string billbankaccount { get; set; }
        [DisplayName("Bill Format")]
        public string billformat { get; set; }
        [DisplayName("Show UPI")]
        public string showupiid { get; set; }
        [DisplayName("Show Qrcode")]
        public string showqrcode { get; set; }
        [DisplayName("Default")]
        public string isdefault { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public IEnumerable<SelectListItem> statelist { get; set; }
        public IEnumerable<SelectListItem> primarybanklist { get; set; }
        public IEnumerable<SelectListItem> designationlist { get; set; }
        public IEnumerable<SelectListItem> ledgerlist { get; set; }
        public IEnumerable<SelectListItem> banklist { get; set; }
        public IEnumerable<SelectListItem> billformatlist { get; set; }
    }
     
    [Table("organizationterms")]
    public class OrganizationTerms
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int organizationid { get; set; }
        [Required(ErrorMessage = "Terms Condition is Required")]
        [DisplayName("Terms and Conditions")]
        public string terms { get; set; }
        [NotMapped]
        public int? flag { get; set; }
    }
    public class ReportOrganizationTerms
    {
        public int id { get; set; }
        public int organizationid { get; set; }
        [DisplayName("Terms and Conditions")]
        public string terms { get; set; }
        [NotMapped]
        public int flag { get; set; }
    }
    [Table("gstsetting")]
    public class Gstsetting
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int organizationid { get; set; }
        public string setledger { get; set; }
        public string setsac{ get; set; }
        public string gstapplicable { get; set; }
        public string setiscess { get; set; }
        public string settype { get; set; }
        public string setgstno { get; set; }
        public Decimal? setigst { get; set; }
        public Decimal? setcess { get; set; }
        public Decimal? setcgst { get; set; }
        public Decimal? setsgst { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }

    }
}
