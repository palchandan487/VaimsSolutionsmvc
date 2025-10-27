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
    [Table("vouchertype")]
    public class Vouchertype
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        [Remote("doesVouchernameExist", "Vouchertype", AdditionalFields = "id", HttpMethod = "POST", ErrorMessage = "Voucher Name already exists.")]
        [Required]
        [DisplayName("Voucher Name")]
        public string vouchername { get; set; }
        [Required]
        [DisplayName("Voucher Type")]
        public string vouchertype { get; set; }
        [DisplayName("Abbrivation")]
        public string abbrivation { get; set; }
        [DisplayName("Voucher Numbering")]
        public string vouchernumbering { get; set; }
        [DisplayName("Prefix")]
        public string prefix { get; set; }
        [DisplayName("Suffix")]
        public string suffix { get; set; }
        [DisplayName("Start")]
        public int? startvoucher { get; set; }
        public string primarynature { get; set; }

        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public int userid { get; set; }
        public string owncreated { get; set; }

        [NotMapped]
        public IEnumerable<SelectListItem> vouchertypelist { get; set; }
        
    }
    public class ReportStatistics
    {
        [DisplayName("Voucher Name")]
        public string vouchername { get; set; }
        public int? vouchercount { get; set; }
    }
}
