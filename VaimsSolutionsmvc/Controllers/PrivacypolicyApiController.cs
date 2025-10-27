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
    public class PrivacypolicyApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get()
        {
            DatabaseContext db1 = new DatabaseContext();
            HttpStatusCode httpcode = HttpStatusCode.OK;
            var rslist = db1.privacypolicy.FirstOrDefault();
            return Request.CreateResponse(httpcode, rslist);
        }
    }
}