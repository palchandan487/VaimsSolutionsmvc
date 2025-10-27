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
    [Table("ledgergroup")]
    public class Ledgergroup
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Group Name")]
        public string groupname { get; set; }
        [Required]
        [DisplayName("Group Type")]
        public string grouptype { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> grouplist { get; set; }
        [DisplayName("Nature of Group")]
        public string primarynature { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> groupnature { get; set; }
        [DisplayName("Effect GP?")]
        public string effectgp { get; set; }
       
    }
    [Table("vouchertype")]
    public class voucher
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        public string vouchername { get; set; }
        [Required]
        public string vourchertype { get; set; }
        public string abbrivation { get; set; }
        public string vouchernumbering { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        
    }
    [Table("ledger")]
    public class Ledger
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        public string groupname { get; set; }
        public IEnumerable<SelectListItem> accountgroup{ get; set; }

        [Required]
        [MaxLength(100)]
        [Remote("doesLedgerNameExist", "ledger", AdditionalFields = "id", HttpMethod = "POST", ErrorMessage = "Ledger name already exists.")]
        public string ledgername { get; set; }

        [MaxLength(100)]
        [Remote("doesaliasNameExist", "ledger", AdditionalFields = "id", HttpMethod = "POST", ErrorMessage = "Alias name already exists.")]
        public string aliasname { get; set; }
        public Decimal? opbal { get; set; }
        [Required]
        public string optype { get; set; }

        private DateTime _fdate = DateTime.Now;

        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public int userid { get; set; }
        public string remarks { get; set; }
        public string owncreate { get; set; }
        [DisplayName("Address")]
        public string address { get; set; }
        [DisplayName("City")]
        public string city { get; set; }
        [DisplayName("State")]
        public string state { get; set; }
        [DisplayName("Pincode")]
        public string pincode { get; set; }
        [DisplayName("GST No")]
        public string gstin { get; set; }
        [DisplayName("Pan No")]
        public string panno { get; set; }
        [DisplayName("A/C Holder Name")]
        public string accountholdername { get; set; }
        [DisplayName("Account No")]
        public string bankaccountno { get; set; }
        [DisplayName("IFSC")]
        public string ifsc { get; set; }
        [DisplayName("Bank Branch")]
        public string bankbranch { get; set; }
        [DisplayName("GST Applicable")]
        public string gstapplicable { get; set; }

        [DisplayName("HSN Code")]
        public string hsncode { get; set; }
        [DisplayName("IGST")]
        public Decimal? igst { get; set; }
        [DisplayName("CGST")]
        public Decimal? cgst { get; set; }
        [DisplayName("SGST")]
        public Decimal? sgst { get; set; }
        public int? clientid { get; set; }

        public IEnumerable<SelectListItem> ddl_state { get; set; }
    }

    public class reportledgermaster
    {
        public int id { get; set; }
        public string groupid { get; set; }
        public string groupname { get; set; }
        public string ledgername { get; set; }
        public string aliasname { get; set; }
        public Decimal opbal { get; set; }
        public string optype { get; set; }
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime created_date { get; set;}
        public string remarks { get; set; }
        [DisplayName("Address")]
        public string address { get; set; }
        [DisplayName("City")]
        public string city { get; set; }
        [DisplayName("State")]
        public string state { get; set; }
        [DisplayName("Pincode")]
        public string pincode { get; set; }
        [DisplayName("GST No")]
        public string gstin { get; set; }
        [DisplayName("Pan No")]
        public string panno { get; set; }
        [DisplayName("A/C Holder Name")]
        public string accountholdername { get; set; }
        [DisplayName("Account No")]
        public string bankaccountno { get; set; }
        [DisplayName("IFSC")]
        public string ifsc { get; set; }
        [DisplayName("Bank Branch")]
        public string bankbranch { get; set; }
        public DateTime? datefrom { get; set; }
        public DateTime? dateto { get; set; }
        public IEnumerable<SelectListItem> ledgerlist { get; set; }
        public IEnumerable<SelectListItem> grouplist { get; set; }
    }
    public class reportgroupsummary
    {
        public string groupid { get; set; }
        public string groupname { get; set; }
        public string ledgername { get; set; }
        public string aliasname { get; set; }
        public Decimal debitamt { get; set; }
        public Decimal creditamt { get; set; }
        public string optype { get; set; }
        public string remarks { get; set; }
        public string url { get; set; }
        public IEnumerable<SelectListItem> grouplist { get; set; }
    }
    public class LedgerMonthlySummary
    {

        [DisplayName("Month")]
        public string monthname { get; set; }
        public string groupname { get; set; }
        public string ledgername { get; set; }
        [DisplayName("Debit")]
        public Decimal? debitamt { get; set; }
        [DisplayName("Credit")]
        public Decimal? creditamt { get; set; }

        [DisplayName("Closing Balance")]
        public Decimal? closingbalance { get; set; }
        public string optype { get; set; }
        public int? monthno { get; set; }
    }
    public class VoucherMonthlyRegister
    {
        [DisplayName("Month")]
        public string monthname { get; set; }
        [DisplayName("Total Voucher")]
        public int? totalvoucher { get; set; }
        public int? monthno { get; set; }
        public int monthyear { get; set; }
    }
}
