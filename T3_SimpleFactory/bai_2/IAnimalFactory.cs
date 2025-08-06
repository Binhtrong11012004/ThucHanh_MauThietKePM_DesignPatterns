using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai_2
{
    public interface IAnimalFactory
    {
        IDog GetDog();
        ITiger GetTiger();

    }
}
