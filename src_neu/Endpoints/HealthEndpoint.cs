using System.Net;

class HealthEndpoint : IEndpoint
{
    public string Path => "/api/health";

    public void HandleRequest(Request request, Response response)
    {
        if (request.Method != "GET")
        {
            response.SendResponse(HttpStatusCode.MethodNotAllowed, "Method Not Allowed");
            return;
        }

        response.SendResponse(
            HttpStatusCode.OK,
            "{\"status\":\"running\"}",
            "application/json"
        );
    }
}
