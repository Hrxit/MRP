using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HttpServerDemo
{
    // wrapper class für HttpListenerResponse
    internal class Response
    {
        private readonly HttpListenerResponse httpResponse;

        public Response(HttpListenerResponse httpResponse)
        {
            this.httpResponse = httpResponse;
        }

        //response-header
        public Dictionary<string, string> Headers { get; private set; } = new Dictionary<string, string>();

        // sendet http-response mit parametern an client
        public void SendResponse(HttpStatusCode statusCode, string statusDescription, string body, string contentType)
        {
            // überträgt alle headers in die response
            foreach (var kv in Headers)
            {
                try { httpResponse.Headers[kv.Key] = kv.Value; } catch { }
            }

           
            byte[] buffer = Encoding.UTF8.GetBytes(body);
            httpResponse.ContentLength64 = buffer.Length;
            httpResponse.StatusCode = (int)statusCode;
            httpResponse.ContentType = contentType;
            httpResponse.StatusDescription = statusDescription;

            // response schreiben und stream schließen
            httpResponse.OutputStream.Write(buffer, 0, buffer.Length);
            httpResponse.OutputStream.Close();
        }
    }
}