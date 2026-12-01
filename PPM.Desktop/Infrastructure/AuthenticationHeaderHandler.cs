using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using PPM.Desktop.Services.Interfaces;

namespace PPM.Desktop.Infrastructure
{
    public class AuthenticationHeaderHandler(ISessionService session) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage requestMessage, CancellationToken cancellationToken)
        {
            if(session.Token is { } token)
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return base.SendAsync(requestMessage, cancellationToken);
        }
    }
}