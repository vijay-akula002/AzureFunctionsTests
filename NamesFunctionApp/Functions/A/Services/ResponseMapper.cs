using AService;
using NameService;

namespace NamesFunctionApp.Functions.A.Services
{
    public class ResponseMapper
    {

        public static GetNamesResponse? MapToNamesServiceResponse(GetANamesResponse resp)
        {
            var aRequest = new GetNamesResponse()
            {
                header = new GetNamesResponseHeader()
                {
                    dateTime = resp.header.requestDateTime,
                    correlationId = resp.header.callingContext
                },
                data = new GetNamesResponseData()
                {
                    Names = MapNames(resp.Names)
                }
            };
            return aRequest;
        }
        private static GetNamesResponseDataCategory[] MapNames(GetAResponseCategory[] categories)
        {
            var mapped = new GetNamesResponseDataCategory[categories.Length];

            for (int i = 0; i < categories.Length; i++)
            {
                var cat = categories[i];

                mapped[i] = new GetNamesResponseDataCategory
                {
                    CategoryName = cat.CategoryName,
                    Name = cat.Name?.ToArray() ?? Array.Empty<string>()
                };
            }

            return mapped;
        }
    }
}