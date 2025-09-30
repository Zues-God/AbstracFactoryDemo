using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstracFactory
{
    public class DemonFactory : ICharacterFactory
    {   public IAssassin CreateAssassin()
        {
            return new DemonAssassin();
        }
        public IHealer CreateHealer()
        {
            return new DemonHealer();
        }
        public IMage CreateMage()
        {
            return new DemonMage();
        }
        public ISummnoner CreateSummoner()
        {
            return new DemonSummoner();
        }
        public ITank CreateTank()
        {
            return new DemonTank();
        }
    }
}
