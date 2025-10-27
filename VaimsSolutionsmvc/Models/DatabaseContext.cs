using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace VaimsSolutionsmvc.Models
{
    public class DatabaseContext:DbContext
    {
        public DatabaseContext()
        {
        }
        public DatabaseContext(string constring) : base()
        {
            // this.Database.Connection.ConnectionString = "Server=localhost;Database=gymdata20202021;Uid=root;Pwd='root';Allow User Variables=true;";
            //string cons = "Server=97.74.80.135;Database=" + database + ";Uid=portalbilling;Pwd='M206!xot';Allow User Variables=true;";
            this.Database.Connection.ConnectionString = constring;
        }
        public DbSet<User> user { get; set; }
        public DbSet<Organization> organization { get; set; }
        public DbSet<OrganizationTerms> organizationterms { get; set; }
        public DbSet<Attendance> attendance { get; set; }
        public DbSet<Employee> employee { get; set; }
        public DbSet<EmployeeLeave> employeeleave { get; set; }
        public DbSet<FinancialYear> financialyear { get; set; }
        public DbSet<Package> package { get; set; }
        public DbSet<ClientRegistration> clientregistration { get; set; }
        public DbSet<ProductCategory> productcategory { get; set; }
        public DbSet<Product> product { get; set; }
        public DbSet<client> client { get; set; }
        public DbSet<Staff> staff { get; set; }
        public DbSet<ClientService> clientservice { get; set; }
        public DbSet<duedate> duedate { get; set; }
        public DbSet<ReportClient> reportproduct { get; set; }
        public DbSet<TicketRaise> ticketraise { get; set; }
        public DbSet<State> state { get; set; }
        public DbSet<Contact> contact { get; set; }
        public DbSet<SubCategory> subcategory { get; set; }
        public DbSet<Invoice> invoice { get; set; }
        public DbSet<InvoiceDetails> invoicedetails { get; set; }
        public DbSet<Invoiceaccount> invoiceaccount { get; set; }
        public DbSet<Bill> bill { get; set; }
        public DbSet<BillDetails> billdetails { get; set; }
        public DbSet<Payment> payment { get; set; }
        public DbSet<ServiceDocumentUpload> servicedocumentupload { get; set; }
        public DbSet<ColorRange> colorrange { get; set; }
        public DbSet<Assignticket> assignticket { get; set; }
        public DbSet<Ledger> ledger { get; set; }
        public DbSet<Ledgergroup> ledgergroup { get; set; }
        public DbSet<Effect> effect { get; set; }
        public DbSet<Vouchertype> vouchertype { get; set; }
        public DbSet<Transaction> transaction { get; set; }
        public DbSet<ReportInvoice> reportinvoice { get; set; }
        public DbSet<Privacypolicy> privacypolicy { get; set; }
        public DbSet<Terms> terms { get; set; }
        public DbSet<Issue> issue { get; set; }
        public DbSet<PreJobs> prejobs { get; set; }
        public DbSet<Maintenance> maintenance { get; set; }
        public DbSet<ServiceTypeTask> servicetypetask { get; set; }
        public DbSet<Jobs> jobs { get; set; }
        public DbSet<ClientJobs> clientjobs { get; set; }
        public DbSet<Request> request { get; set; }
        public DbSet<NotificationData> notificationdata { get; set; }
        public DbSet<UpdateApp> updateapp { get; set; }
        public DbSet<Uploadsoftware> uploadsoftware { get; set; }
    }
}