using Trialx.DomainLogic.DTOs;

namespace Trialx.AppInfra.SmsHelper;

public interface IExcelParser
{
    List<SmsRecipient> ParseRecipientsFromBase64(string base64);
}