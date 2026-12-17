using GMCHPatientImagesDtos.DTOs;
using GMCHPatientImagesFramework.Services.Interfaces;
using GMCHPatientImagesFramework.Type;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GMCHPatientImages.Controllers
{
    [Route("api/patientimagessms")]
    [ApiController]
    public class WhatsAppAPIController : BaseController
    {
        private IWhatsAppAPIService _whatsAppAPIService;
        public WhatsAppAPIController(IWhatsAppAPIService whatsAppAPIService)
        {
            _whatsAppAPIService = whatsAppAPIService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromQuery] string msgMode)
        {
            var response = await _whatsAppAPIService.GetAllAsync(msgMode);

            if (response.Success)
            {
                int sentCount = 0;

                // 2. Loop through reminders
                foreach (var r in response.ReturnValue)
                {
                    var dto = new WhatsAppAPIRequestDTO
                    {
                        TransactionId = r.ID,
                        campaignName = r.CampaignName,
                        destination = r.Destination,
                        userName = WhatsAppAPIConstantsDTO.UserName,
                        //templateParams = new List<string> { r.TemplateParams },
                        templateParams = (r.TemplateParams ?? string.Empty)
                        .Split(
                            new[] { "||" },
                            StringSplitOptions.None
                        )
                        .Select(x => x.Trim())
                        .ToList(),
                        source = WhatsAppAPIConstantsDTO.Source,
                        paramsFallbackValue = new Dictionary<string, string>
                        {
                            { "FirstName", "user" }
                        }
                    };

                    var result = await _whatsAppAPIService.SendWhatsAppMessageAsync(dto);
                    if (result.Success)
                        sentCount++;

                    //var campaigns = new[]
                    //{
                    //    WhatsAppAPIConstantsDTO.CampaignNameVaccineDueReminder,
                    //    WhatsAppAPIConstantsDTO.CampaignNameVaccineDueReminderHindi
                    //};

                    //foreach (var campaign in campaigns)
                    //{
                    //    dto.campaignName = campaign;
                    //    var result = await _whatsAppAPIService.SendWhatsAppMessageAsync(dto);
                    //    if (result.Success)
                    //        sentCount++;
                    //}
                }

                return Ok(new { TotalReminders = response.ReturnValue.Count, Sent = sentCount });
            }
            else
                return BadRequest(response); // fallback
        }
    }    
}
