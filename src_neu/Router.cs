using System.Collections.Generic;

class Router
{
    private Dictionary<string, IEndpoint> endpoints = new();

    public void AddEnpoint(IEndpoint endpoint)
    {
        endpoints[endpoint.Path] = endpoint;
    }

    public IEndpoint GetEndpoint(string path)
    {
        endpoints.TryGetValue(path, out var endpoint);
        return endpoint;
    }
}
