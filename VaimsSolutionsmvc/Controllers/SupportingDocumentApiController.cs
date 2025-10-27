using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class SupportingDocumentApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid,string clientuserid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<SupportingDocument> rslist = new List<SupportingDocument>();
            if (rs.Count() > 0)
            {
                 string ip = "97.74.80.135";
               // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                httpcode = HttpStatusCode.OK;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
         
                if (!string.IsNullOrEmpty(tokenaccess))
                {
                    using (DatabaseContext db = new DatabaseContext(constring))
                    {
                        rslist = db.Database.SqlQuery<SupportingDocument>("select SupportingDocument.id,SupportingDocument.documentname from SupportingDocument order by documentname").ToList();
                    }
                }
            }
            return Request.CreateResponse(httpcode, rslist);
        }
       
    }

}