using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.AppBack.LoadCountries;

public interface IApiService
{
    Task<Response> GetListAsync<T>(string servicePrefix, string controller);
}