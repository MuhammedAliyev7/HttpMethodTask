using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class CarCommand
    {
        public HttpMethods Method { get; set; }
        public Car Car { get; set; }
    }
}
