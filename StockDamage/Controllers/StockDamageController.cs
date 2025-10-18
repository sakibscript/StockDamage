using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace StockDamage.Controllers
{
    public class StockDamageController : ApiController
    {
        [HttpPost]
        [Route("api/stockdamage/add")]
        public HttpResponseMessage Add(StockDamageDTO sd)
        {
            try
            {
                var data = StockDamageService.Add(sd);
                return Request.CreateResponse(HttpStatusCode.OK, data);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("api/stockdamage/{id}")]
        public HttpResponseMessage View(int id)
        {
            try
            {
                var data = StockDamageService.View(id);
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Stock damage item not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/stockdamage/all")]
        public HttpResponseMessage View()
        {
            try
            {
                var data = StockDamageService.View();
                if (data == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Stock damage data not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        [Route("api/stockdamage/edit")]
        public HttpResponseMessage Edit (StockDamageDTO sd)
        {
            try
            {
                var data = StockDamageService.Edit(sd);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/stockdamage/delete")]
        public HttpResponseMessage Delete(int id) {
            try
            {
                var data = StockDamageService.Delete(id);
                if(!data)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Stock damage item not found.");
                }
                return Request.CreateResponse(HttpStatusCode.OK, "Stock damage item deleted successfully.");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        //[HttpPost]
        //[Route("api/stockdamage/save")]
        //public HttpResponseMessage SaveStockDamages(List<StockDamageDTO> damageEntries)
        //{
        //    try
        //    {
        //        if (damageEntries == null || damageEntries.Count == 0)
        //        {
        //            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No stock damage entries provided.");
        //        }

        //        var result = StockDamageService.SaveStockDamages(damageEntries);

        //        if (result != null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.OK, new { Message = "Stock damages saved successfully." });
        //        }
        //        else
        //        {
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed to save stock damages.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}
        [HttpPost]
        [Route("api/stockdamage/save")]
        public HttpResponseMessage SaveStockDamages([FromBody] List<StockDamageDTO> damageEntries)
        {
            try
            {
                if (damageEntries == null || damageEntries.Count == 0)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No stock damage entries provided.");
                }

                bool isSaved = StockDamageService.SaveStockDamages(damageEntries);

                if (isSaved)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { Message = "Stock damages saved successfully." });
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed to save stock damages.");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error: " + ex.Message);
            }
        }

    }
}
