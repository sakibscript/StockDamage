using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Stock.Controllers
{
    public class StockController : ApiController
    {
        [HttpPost]
        [Route("api/stock/add")]
        public HttpResponseMessage Add(StockDTO s)
        {
            try
            {
                var data = StockService.Add(s);
                return Request.CreateResponse(HttpStatusCode.OK, data);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("api/stock/{id}")]
        public HttpResponseMessage View(int id)
        {
            try
            {
                var data = StockService.View(id);
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Stock item not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/stock/all")]
        public HttpResponseMessage View()
        {
            try
            {
                var data = StockService.View();
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Stock data not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("api/stock/edit")]
        public HttpResponseMessage Edit(StockDTO s)
        {
            try
            {
                var data = StockService.Edit(s);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/stock/delete")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = StockService.Delete(id);
                if (!data)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Stock item not found.");
                }
                return Request.CreateResponse(HttpStatusCode.OK, "Stock item deleted successfully.");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/stock/view/{subItemId}")]
        public HttpResponseMessage ViewBySubItemId(int subItemId)
        {
            try
            {
                var data = StockService.GetBySubItemId(subItemId);
                if (data == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "No stock found" });

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }


    }
}
