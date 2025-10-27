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
    public class MaintenanceApiController : ApiController
    {
        DatabaseContext db = new DatabaseContext();
        public HttpResponseMessage Get()
        {
            var status = db.maintenance.FirstOrDefault().status;
            return Request.CreateResponse(HttpStatusCode.OK, status);
        }

        }
}
