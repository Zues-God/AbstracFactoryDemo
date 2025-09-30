using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AbstracFactory
{
    public interface ITank
    {
        string getName();
    }
    public interface IHealer
    {
        string getName();
    }
    public interface IMage
    {
        string getName();
    }
    public interface ISummnoner
    {
        string getName();
    }
    public interface IAssassin
    {
        string getName();
    }

}
