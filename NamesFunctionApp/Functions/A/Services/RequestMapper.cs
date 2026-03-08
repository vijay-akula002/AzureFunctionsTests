using AService;
using NameService;

namespace NamesFunctionApp.Functions.A.Services
{
    public class RequestMapper
    {
        public static GetANamesRequest? MapToAServiceRequest(GetNamesRequest request)
        {
            var  aRequest = new GetANamesRequest()
            {
                header = new GetAHeader()
                {
                    requestor = request.header.user,
                    requestDateTime = request.header.dateTime,
                    callingContext = request.header.application
                },
                filter = new GetAFilter()
                {
                    includeNames = request.data.filter.includeNames,
                    includeTrees = request.data.filter.includeTrees,
                    includeRoads = request.data.filter.includeRoads
                }
            };
            return aRequest;
        }
    }
}