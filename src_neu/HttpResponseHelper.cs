using System.Net;
using System.Text;
using Newtonsoft.Json;

namespace MRP.Helpers
{
    public static class HttpResponseHelper
    {
        public static void Json(HttpListenerResponse response, int statusCode, object payload)
        {
            var json = JsonConvert.SerializeObject(payload);
            var buffer = Encoding.UTF8.GetBytes(json);

            response.StatusCode = statusCode;
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.Close();
        }

        public static void Error(HttpListenerResponse response, int statusCode, string message)
        {
            Json(response, statusCode, new { error = message });
        }

        public static void NoContent(HttpListenerResponse response)
        {
            response.StatusCode = 204;
            response.Close();
        }
    }
}
