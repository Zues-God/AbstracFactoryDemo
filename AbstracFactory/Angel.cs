using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstracFactory
{
   public class AngelTank : ITank
    {
        public string getName()
        {
            return "Guardian Seraph";
        }
    }
    public class AngelHealer : IHealer
    {
        public string getName()
        {
            return "Divine Acolyte";
        }
    }
    public class AngelMage : IMage
    {
        public string getName()
        {
            return "Celestial Arcanist";
        }
    }
    public class AngelSummoner : ISummnoner
    {
        public string getName()
        {
            return "Light Conjurer";
        }
    }
    public class AngelAssassin : IAssassin
    {
        public string getName()
        {
            return "Radiant Bladesworn";
        }
    }



}
