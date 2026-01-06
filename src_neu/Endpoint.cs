using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HttpServerDemo
{
    internal abstract class Endpoint
    {
        protected string name;

        protected Endpoint(string name)
        {
            this.name = name;
        }
    }
}
