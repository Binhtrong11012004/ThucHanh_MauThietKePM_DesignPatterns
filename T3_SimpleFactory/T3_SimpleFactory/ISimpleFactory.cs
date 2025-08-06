using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_SimpleFactory
{
    public abstract class ISimpleFactory
    {
        public abstract IAnimal CreateAnimal();
    }
}
