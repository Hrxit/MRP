using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HttpServerDemo
{
    internal interface IEndpoint
    {
        void HandleRequest(Request request, Response response);
        public bool IsEnpoint(string endpointName);
    }
}
