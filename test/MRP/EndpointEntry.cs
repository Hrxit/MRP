using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HttpServerDemo
{
    internal class EndpointEntry
    {
        public string Path { get; set; }
        public MethodType Type { get; set; }

        public EndpointEntry(string path, MethodType type)
        {
            Path = path;
            Type = type;
        }
    }
}
