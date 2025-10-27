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
    [Table("servicetype")]
    public class ServiceType
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [MaxLength(100)]
        [RegularExpression(@"^[\sa-zA-Z0-9,@()-.]*$", ErrorMessage = "Allowed Only Alphabhats,Digit,(),-")]
        [DisplayName("Service Type")]
        public string name { get; set; }
        [DisplayName("Service Category")]
        public string servicecategory { get; set; }
        [DisplayName("Fees")]
        public Decimal fees { get; set; }
        [DisplayName("Frequency")]
        public string frequency { get; set; }
        [DisplayName("Ledger Name")]
        public string ledgername { get; set; }
        [DisplayName("Service Print Name")]
        public string printname { get; set; }
        [DisplayName("Estimated Days")]
        public string estimateddays { get; set; }
        [DisplayName("Filling Info")]
        public string fillinginfo { get; set; }
        [DisplayName("Udin")]
        public string udin { get; set; }
        [DisplayName("Auto Billing")]
        public string autobilling { get; set; }
        [DisplayName("Link Document")]
        public string linkdocument { get; set; }
        public string hsncode { get; set; }
        public string printtext { get; set; }
        public string remarks { get; set; }
        public string dependjobs { get; set; }
        public string defaultremarks { get; set; }
        public string allowduplicate { get; set; }
        public string addon { get; set; }
        public string ischecked { get; set; }
        public string meaning { get; set; }
        public string whychoose { get; set; }
        //public string advantage { get; set; }
        //public string disadvantage { get; set; }
        public string otherdetails { get; set; }

        public IEnumerable<SelectListItem> servicecategorylist { get; set; }
        public IEnumerable<SelectListItem> frequenctlist { get; set; }
        public IEnumerable<SelectListItem> documentlist { get; set; }
        public IEnumerable<SelectListItem> servicedocumentlist { get; set; }
        public IEnumerable<SelectListItem> processlist { get; set; }
        public IEnumerable<SelectListItem> faqlist { get; set; }
        public IEnumerable<SelectListItem> taglist { get; set; }
        public IEnumerable<SelectListItem> supportingdocumentlist { get; set; }
        public IEnumerable<SelectListItem> servicenamelist { get; set; }
        public IEnumerable<SelectListItem> servicetypelist { get; set; }
        public IEnumerable<SelectListItem> ledgerlist { get; set; }
        public IEnumerable<SelectListItem> advantagelist { get; set; }
        public IEnumerable<SelectListItem> disadvantagelist { get; set; }
    }

    [Table("servicetype_task")]
    public class ServiceTypeTask
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string servicetypename { get; set; }
        [Required]
        [DisplayName("Task")]
        public string task { get; set; }
        public  int? sequence { get; set; }
        public Decimal? weightage { get; set; }
        public string taskdocument { get; set; }
    }
    [Table("servicetype_dependentjobs")]
    public class ServiceTypeDependentjobs
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string servicetypename { get; set; }
        [Required]
        [DisplayName("Service Category")]
        public string servicecategory { get; set; }
        public string servicename { get; set; }
    }

    [Table("servicetype_addon")]
    public class ServiceTypeAddon
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string servicetypename { get; set; }
        public string servicename { get; set; }
    }

    [Table("serviceperiod")]
    public class ServicePeriod
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Service Category")]
        [Required]
        public string servicecategory { get; set; }
        [Required]
        [DisplayName("Service Name")]
        public string servicename { get; set; }
        [Required]
        [DisplayName("Finacialyear")]
        public string finacialyear { get; set; }
        public string period { get; set; }
    }

    [Table("service_faq")]
    public class ServiceFaq
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string service_name { get; set; }
        public string question { get; set; }
        public string answer { get; set; }
       
    }

    [Table("service_documnet")]
    public class ServiceDocument
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string service_name { get; set; }
        public string particulars { get; set; }
        public string docxrequired { get; set; }

    }

    [Table("service_process")]
    public class ServiceProcess
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string service_name { get; set; }
        public string process { get; set; }
        
    }

    [Table("service_tag")]
    public class ServiceTag
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string service_name { get; set; }
        public string tags { get; set; }
    }

    [Table("service_advantage")]
    public class ServiceAdvantage
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string service_name { get; set; }
        public string advantage { get; set; }
    }
    [Table("service_disadvantage")]
    public class ServiceDisadvantage
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        [DisplayName("Service Type")]
        public string service_name { get; set; }
        public string disadvantage { get; set; }
    }

}
