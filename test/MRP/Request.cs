using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HttpServerDemo
{
    public enum MethodType
    {
        GET,
        POST,
        PUT,
        DELETE,
        OTHER
    }

    // wrapper class für HttpListenerRequest
    internal class Request
    {
        public MethodType Method { get; private set; }
        public string Endpoint { get; private set; } = "";
        public List<string> Path { get; private set; } = new();
        public string ContentType { get; private set; } = "";
        public Dictionary<string, string>? Headers { get; private set; } = new();
        public string Body { get; private set; } = "";
        public Dictionary<string, string> QueryParamters { get; private set; } = new();

        // parst HttpListenerRequest in request-objekt
        public Request(HttpListenerRequest httpRequest)
        {
            // konvertiere http methode in enum
            if (httpRequest.HttpMethod == "GET")
                Method = MethodType.GET;
            else if (httpRequest.HttpMethod == "POST")
                Method = MethodType.POST;
            else if (httpRequest.HttpMethod == "PUT")
                Method = MethodType.PUT;
            else if (httpRequest.HttpMethod == "DELETE")
                Method = MethodType.DELETE;
            else
                Method = MethodType.OTHER;

            
            string[] splitString = httpRequest.Url.AbsolutePath.Split("/");
            Endpoint = splitString[2];
            for (int i = 3; i < splitString.Length; i++)
            {
                Path.Add(splitString[i]);
            }
            if (Path.Count == 0)
                Path.Add("");

            // extrahiert query parameter
            foreach (string key in httpRequest.QueryString.AllKeys)
            {
                string value = httpRequest.QueryString[key];
                QueryParamters.Add(key, value);
            }

            // content type setzen
            ContentType = httpRequest.ContentType != null ? httpRequest.ContentType : "";

            // alle http-headers kopieren
            foreach (string key in httpRequest.Headers.AllKeys)
            {
                string value = httpRequest.Headers[key];
                Headers.Add(key, value);
            }

            // request body lesen wenn vorhanden
            if (httpRequest.HasEntityBody)
            {
                var bodyStream = httpRequest.InputStream;
                var encoding = httpRequest.ContentEncoding;
                var reader = new StreamReader(bodyStream, encoding);
                Body = reader.ReadToEnd();
                reader.Close();
                bodyStream.Close();
            }
        }
    }
}