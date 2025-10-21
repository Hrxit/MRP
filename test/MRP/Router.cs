using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HttpServerDemo
{
    internal class Router
    {
        List<IEndpoint> endpoints = new List<IEndpoint>();

        public void AddEnpoint(IEndpoint endpoint)
        {
            endpoints.Add(endpoint);
        }

        public IEndpoint GetEndpoint(string endpointName)
        {
            foreach (var endpoint in endpoints)
            {
                if (endpoint.IsEnpoint(endpointName))
                {
                    return endpoint;
                }
            }

            return null;
        }
    }
}
