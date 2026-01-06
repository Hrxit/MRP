using System.Net;
using System.Text;

public class Response
{
    private readonly HttpListenerResponse response;

    public Response(HttpListenerResponse response)
    {
        this.response = response;
    }

    public void SendResponse(HttpStatusCode status, string body, string contentType = "text/plain")
    {
        byte[] buffer = Encoding.UTF8.GetBytes(body);
        response.StatusCode = (int)status;
        response.ContentType = contentType;
        response.ContentLength64 = buffer.Length;

        response.OutputStream.Write(buffer, 0, buffer.Length);
        response.OutputStream.Close();
    }
}
