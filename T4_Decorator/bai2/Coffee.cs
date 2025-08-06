using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai2
{
    public class Coffee : ICoffee
    {
        public double Cost()
        {
            return 10; //giá cà phê cơ bản
        }
    }
}
