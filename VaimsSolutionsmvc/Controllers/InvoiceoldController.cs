using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.HelperClass;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class InvoiceoldController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
            return View();
        }
        [Authorize]
        public JsonResult Save()
        {
            int vs = 0;
            //Class1 cc = new Class1();
            //string sql = "select clientid,productid from duedate where month(startdate)=" + DateTime.Today.Month + " and year(startdate)=" + DateTime.Today.Year + " group by clientid ";
            //var rs = db.Database.SqlQuery<Duedate1>(sql).ToList();
            //foreach(var item in rs)
            //{
            //    int invno = 0;
            //    string sql1 = "SELECT max(invno) FROM invoice";
            //    string srno = cc.datareader(sql1);
            //    if (srno == "")
            //    {
            //        invno = 1;
            //    }
            //    else
            //    {
            //        invno = Convert.ToInt32(srno) + 1;
            //    }

            //    string sql2 = "select *from duedate where month(startdate)=" + DateTime.Today.Month + " and year(startdate)=" + DateTime.Today.Year + " and clientid=" + item.clientid + " ";
            //    var rs1 = db.Database.SqlQuery<duedate>(sql2).ToList();
            //    int total = 0;
            //    if(rs1.Count()>0)
            //    total =Convert.ToInt32(rs1.Sum(c => c.amount));

            //    Invoiceold inv = new Invoiceold();
            //    inv.invno = invno;
            //    inv.date = DateTime.Today.Date;
            //    inv.clientid = item.clientid;
            //    inv.invoicamount = total;
            //    db.invoice.Add(inv);
            //    db.SaveChanges();
            //    int lid = inv.id;

            //    foreach(var item1 in rs1)
            //    {
            //        string monthname = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(DateTime.Today.Month);
            //        if (item1.frequency == "Quarterly")
            //        {
            //            string monthname1 = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(DateTime.Today.AddMonths(2).Month);
            //            monthname += "-" + monthname1;
            //        }
            //        InvoiceDetails details = new InvoiceDetails();
            //        details.invno = lid;
            //        details.productid = item.productid;
            //        details.monthname = monthname;
            //        details.frequency = item1.frequency;
            //        details.amt =(int)item1.amount;
            //        db.invoicedetails.Add(details);
            //        db.SaveChanges();
            //        Download(lid);
            //    }
            //}
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        //[Authorize]
        //public ActionResult Download(int id)
        //{
            //List<PrintInvoice> adm = new List<PrintInvoice>();
            //ReportDocument rd = new ReportDocument();
            //rd.Load(Path.Combine(Server.MapPath("~/Report"), "PrintInvoice.rpt"));
            //var query = (from n in db.invoice.Where(a => a.id == id)
            //             join m in db.invoicedetails on n.id equals m.invno
            //             join t in db.clientregistration on n.clientid equals t.id
            //             join p in db.product on m.productid equals p.id
            //             select new { n.id,n.invno,n.date,clientname=t.name,t.address,t.city,t.state,t.pincode,t.phoneno,t.email,t.gstno,m.frequency,m.monthname,n.invoicamount, n.remarks,productname=p.name,m.amt }).Distinct();

            //var ssza = query.ToList();
            //if (ssza.Count > 0)
            //{

            //    String companyname = "", companyaddress = "", companystate = "",companywebsite="",companypanno="",companygstno="", signature="",bankname = "", accountno = "", ifsc = "",phone="",mobile="",email="",companylogo="";
            //    var comp = db.organization.FirstOrDefault();
            //    if(comp!=null)
            //    {
            //        companyname = comp.organization;
            //        companyaddress = comp.address+ " " + comp.city+ " "+comp.state+ " " + comp.pincode;
            //        companystate = comp.state;
            //        phone ="Phone No:"+comp.phone + " Mobile No.:"+ comp.mobile;                  
            //        bankname = comp.primarybankname;
            //        accountno = comp.primaryaccountno;
            //        ifsc = comp.primaryifsc;
            //        email = comp.email;
            //        companywebsite = comp.website;
            //        companypanno = comp.pan;
            //        companygstno = comp.gstno;
            //        companylogo = comp.logo;
            //        signature = comp.signatorysign1;
            //    }

            //    foreach (var item in query.ToList())
            //    {
            //        var ms = db.state.FirstOrDefault(a => a.state == item.state);
            //        string statecode = "";
            //        if (ms != null)
            //            statecode = ms.gstcode;

            //        var ms1 = db.state.FirstOrDefault(a => a.state == companystate);
            //        string companystatecode = "";
            //        if (ms1 != null)
            //            companystatecode = ms1.gstcode;

            //        adm.Add(new PrintInvoice
            //        {
            //           companyname = companyname.ToUpper(),
            //           companyaddress = companyaddress,
            //           companystate = companystate,
            //           companyphone = phone,
            //           companylogo = companylogo,
            //           companywebsite ="Website:"+companywebsite + " Email"+comp.email,
            //           companygstno="GSTN:"+companygstno+ "PAN:"+companypanno,
            //           signature=signature,
            //           invno =item.invno.ToString(),
            //           clientname=item.clientname,
            //           clientaddress=item.address + " " +item.city,
            //           clientcontactno=item.phoneno,
            //           clientstate=item.state+ " "+ item.pincode,
            //           clientgstno="",
            //           date=item.date,
            //           placeofsupply=item.state,
            //           statecodesupplier=statecode,
            //           statecodereceiver=companystatecode,
            //           bankname= bankname,
            //           accountno= accountno,
            //           ifsc=ifsc,
            //           service=item.productname,
            //           sac="",
            //           amount=item.amt,
            //           invoiceamount=item.invoicamount
            //        });
            //    }
            //}

            //rd.SetDataSource(adm);
            //Response.Buffer = false;
            //Response.ClearContent();
            //Response.ClearHeaders();


            //rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait;
            //rd.PrintOptions.ApplyPageMargins(new CrystalDecisions.Shared.PageMargins(5, 5, 5, 5));
            //rd.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;

            //Stream stream = rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            //stream.Seek(0, SeekOrigin.Begin);

            //var dpm = Helper.base64Decode("aGd6dGtjc2x5eHR1bm5wbA==");

            //using (MailMessage mm = new MailMessage("vaimsdata@gmail.com", "lalitkumar.asl@gmail.com"))
            //{
            //    mm.Attachments.Add(new Attachment(stream, "Bill-" + ssza.FirstOrDefault().invno + ".pdf"));
            //    mm.Subject = "Invoice";
                
            //    mm.IsBodyHtml = true;
            //    SmtpClient smtp = new SmtpClient();
            //    smtp.Host = "smtp.gmail.com";
            //    smtp.EnableSsl = true;
            //    NetworkCredential NetworkCred = new NetworkCredential("vaimsdata@gmail.com", dpm);
            //    smtp.UseDefaultCredentials = true;
            //    smtp.Credentials = NetworkCred;
            //    smtp.Port = 587;
            //    smtp.Send(mm);
            //}

            //return File(stream, "application/pdf", "Bill-" + ssza.FirstOrDefault().invno + ".pdf");
        //}
        //[Authorize]
        //public ActionResult DownloadPDF(int id)
        //{
        //    //try
        //    //{
        //    List<PrintInvoice> adm = new List<PrintInvoice>();
        //    ReportDocument rd = new ReportDocument();
        //    rd.Load(Path.Combine(Server.MapPath("~/Report"), "PrintInvoice.rpt"));
        //    //var s = db.student.Select(a => new StudentSummary { id = a.id, enrollment = a.enrollment.ToString(), admissiontype = a.admissioncode.ToString(), studycenter = a.studycenter.ToString(), course = a.coursecode.ToString(), semester = a.semester, sesion = a.sesion, year = a.year, name = a.name, fathername = a.fathername, mothername = a.mothername, dob = a.dob, email = a.email, address = a.address, contactno = a.contactno, emergencycontactno = a.emergencycontactno, guardianname = a.guardianname, guardiancontactno = a.guardiancontactno, guardianemail = a.guardianemail }).ToList();
        //    var query = (from n in db.invoice.Where(a => a.id == id)
        //                 join m in db.invoicedetails on n.id equals m.invno
        //                 join t in db.clientregistration on n.clientid equals t.id
        //                 join p in db.product on m.productid equals p.id
        //                 select new { n.id, n.invno, n.date, clientname = t.name, t.address, t.city, t.state, t.pincode, t.phoneno, t.email, t.gstno, m.frequency, m.monthname, n.invoicamount, n.remarks, productname = p.name, m.amt }).Distinct();

        //    var ssza = query.ToList();
        //    if (ssza.Count > 0)
        //    {

        //        foreach (var item in query.ToList())
        //        {
        //            var ms = db.state.FirstOrDefault(a => a.state == item.state);
        //            string statecode = "";
        //            if (ms != null)
        //                statecode = ms.gstcode;
        //            adm.Add(new PrintInvoice
        //            {
        //                invno = item.invno.ToString(),
        //                clientname = item.clientname,
        //                clientaddress = item.address + " " + item.city,
        //                clientcontactno = item.phoneno,
        //                clientstate = item.state + " " + item.pincode,
        //                clientgstno = "",
        //                date = item.date,
        //                placeofsupply = item.state,
        //                statecodesupplier = statecode,
        //                statecodereceiver = "07",
        //                bankname = "Punjab National Bank",
        //                branchname = "Shalimar Bagh",
        //                accountno = "50141132000693",
        //                ifsc = "PUNB0501410",
        //                service = item.productname,
        //                sac = "",
        //                amount = item.amt,
        //                invoiceamount = item.invoicamount
        //            });
        //        }
        //    }

        //    rd.SetDataSource(adm);
        //    Response.Buffer = false;
        //    Response.ClearContent();
        //    Response.ClearHeaders();


        //    rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait;
        //    rd.PrintOptions.ApplyPageMargins(new CrystalDecisions.Shared.PageMargins(5, 5, 5, 5));
        //    rd.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;

        //    Stream stream = rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
        //    stream.Seek(0, SeekOrigin.Begin);

        //    return File(stream, "application/pdf", "Bill-" + ssza.FirstOrDefault().invno + ".pdf");

        //    //}
        //    //catch { }
        //}
    }
}
public class Duedate1
{
    public int clientid { get; set; }
    public int productid { get; set; }
}