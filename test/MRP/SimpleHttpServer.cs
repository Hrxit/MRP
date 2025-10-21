using HttpServerDemo;
using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;

internal class SimpleHttpServer
{
    Router router = new Router();

    // registriert neuen endpoint beim router
    public void AddEndpoint(IEndpoint endpoint)
    {
        router.AddEnpoint(endpoint);
    }

    // startet http-server und verarbeitet request
    public void Run()
    {
        var listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:8080/");
        listener.Start();
        Console.WriteLine("Listening on http://localhost:8080/");

        try
        {
            while (true)
            {
                // watet auf request 
                var context = listener.GetContext();
                try
                {
                    HttpListenerRequest req = context.Request;
                    HttpListenerResponse resp = context.Response;

                    // wrapping in eigene request und response objekt
                    Request request = new Request(req);
                    Response response = new Response(resp);

                    // route request zu passenden endpoint
                    IEndpoint endpoint = router.GetEndpoint(request.Endpoint);
                    if (endpoint != null)
                        endpoint.HandleRequest(request, response);
                    else
                        response.SendResponse(HttpStatusCode.BadRequest, "bad request", "", "application/json");
                }
                catch (Exception ex)
                {
                    // fehler isolieren
                    Console.Error.WriteLine(ex);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
        }
        finally
        {
            // cleanup
            listener.Stop();
            listener.Close();
        }
    }
}