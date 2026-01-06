using System;
using System.Net;

internal class SimpleHttpServer
{
    private readonly Router router;

    public SimpleHttpServer()
    {
        router = new Router();
    }


    public void AddEndpoint(IEndpoint endpoint)
    {
        router.AddEnpoint(endpoint);
    }

    public void Run()
    {
        HttpListener listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:8080/");
        listener.Start();

        Console.WriteLine("HTTP Server gestartet auf http://localhost:8080/");
        Console.WriteLine("Beispiel: GET /ping");

        try
        {
            while (true)
            {
                HttpListenerContext context = listener.GetContext();

                Request request = new Request(context.Request);
                Response response = new Response(context.Response);

                IEndpoint endpoint = router.GetEndpoint(request.Endpoint);

                if (endpoint != null)
                {
                    endpoint.HandleRequest(request, response);
                }
                else
                {
                    response.SendResponse(
                        HttpStatusCode.NotFound,
                        "Endpoint not found"
                    );
                }
            }
        }
        catch (HttpListenerException ex)
        {
            Console.Error.WriteLine("HttpListener Fehler: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Server Fehler: " + ex.Message);
        }
        finally
        {
            listener.Stop();
            listener.Close();
        }
    }
}
