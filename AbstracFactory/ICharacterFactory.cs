using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstracFactory
{
    public interface ICharacterFactory
    {
        ITank CreateTank();
        IHealer CreateHealer(); 
        IMage CreateMage();
        ISummnoner CreateSummoner();
        IAssassin CreateAssassin();

    }
}
