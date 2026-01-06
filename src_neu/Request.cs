using System.Collections.Generic;
using System.IO;
using System.Net;

public class Request
{
    private readonly HttpListenerRequest request;

    public string Endpoint => request.Url.AbsolutePath;
    public string Method => request.HttpMethod;
    public long ContentLength => request.ContentLength64;
    public Stream Body => request.InputStream;

    public Dictionary<string, string> Headers { get; }

    public Request(HttpListenerRequest request)
    {
        this.request = request;
        Headers = new Dictionary<string, string>();

        foreach (string key in request.Headers.AllKeys)
        {
            Headers[key] = request.Headers[key];
        }
    }
}
