using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Godown.Controllers
{
    public class GodownController : ApiController
    {
        [HttpPost]
        [Route("api/godown/add")]
        public HttpResponseMessage Add(GodownDTO g)
        {
            try
            {
                var data = GodownService.Add(g);
                return Request.CreateResponse(HttpStatusCode.OK, data);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("api/godown/{id}")]
        public HttpResponseMessage View(int id)
        {
            try
            {
                var data = GodownService.View(id);
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Godown not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/godown/all")]
        public HttpResponseMessage View()
        {
            try
            {
                var data = GodownService.View();
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Godown data not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("api/godown/edit")]
        public HttpResponseMessage Edit(GodownDTO g)
        {
            try
            {
                var data = GodownService.Edit(g);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/godown/delete")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = GodownService.Delete(id);
                if (!data)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Godown not found.");
                }
                return Request.CreateResponse(HttpStatusCode.OK, "Godown deleted successfully.");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

    }
}
