using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeHomework
{
    public interface IMyCloneable<out T>
    {
        T Clone();
    }
}
