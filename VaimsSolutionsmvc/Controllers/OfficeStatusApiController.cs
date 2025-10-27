using VaimsSolutionsmvc.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace VaimsSolutionsmvc.Controllers
{
    public class OfficeStatusApiController : ApiController
    {
        public HttpResponseMessage Get(string vaofficeid)
        {
            string status = "Deactive";
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.FirstOrDefault(a => a.clientid == vaofficeid);
            if (rs!=null)
            {
                status = rs.status;
            }
            return Request.CreateResponse(HttpStatusCode.OK, status);
        }


    }

}
