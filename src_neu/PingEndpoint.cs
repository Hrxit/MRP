using System.Net;

class PingEndpoint : IEndpoint
{
    public string Path => "/ping";

    public void HandleRequest(Request request, Response response)
    {
        response.SendResponse(HttpStatusCode.OK, "{\"status\":\"ok\"}", "application/json");
    }
}
