using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstracFactory
{
   public class AngelFactory : ICharacterFactory

    {
        public IAssassin CreateAssassin()
        {
            return new AngelAssassin();
        }
        public IHealer CreateHealer()
        {
            return new AngelHealer();
        }
        public IMage CreateMage()
        {
            return new AngelMage();
        }
        public ISummnoner CreateSummoner()
        {
            return new AngelSummoner();
        }
        public ITank CreateTank()
        {
            return new AngelTank();
        }
    }
}
