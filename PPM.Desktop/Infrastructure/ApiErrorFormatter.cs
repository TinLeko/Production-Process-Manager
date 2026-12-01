using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using PPM.Desktop.Models;
using Refit;

namespace PPM.Desktop.Infrastructure
{
    public static class ApiErrorFormatter
    {
        public static async Task<string> FormatErrorAsync(Exception exception)
        {
            switch (exception)
            {
                case ApiException apiException:
                try
                    {
                        var apiProblem = await apiException.GetContentAsAsync<ApiProblem>();
                        if(apiProblem?.Errors?.Count > 0)
                            return string.Join(Environment.NewLine, apiProblem.Errors.SelectMany(e => e.Value));
                        if(!string.IsNullOrWhiteSpace(apiProblem?.Detail))
                            return apiProblem.Detail;
                        if(!string.IsNullOrWhiteSpace(apiProblem?.Title))
                            return apiProblem.Title;
                    }
                catch { }
                
                if(apiException.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return "Your session is invalid or has expired. Please log in again.";
                }
                else
                {
                    return $"{(int)apiException.StatusCode} {apiException.ReasonPhrase}";
                }
                
                case TaskCanceledException:
                    return "The request timed out.";
                
                default:
                return exception.Message;
            }
        }
    }
}