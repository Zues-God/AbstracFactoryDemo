using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstracFactory
{
    public class DemonTank : ITank
    {
        public string getName()
        {
            return "Infernal Juggernaut";
        }
    }   
    public class DemonHealer : IHealer
    {
        public string getName()
        {
            return "Blood Pries";
        }
    }
    public class DemonMage : IMage
    {
        public string getName()
        {
            return "Hellfire Warlock";
        }
    }
    public class DemonSummoner : ISummnoner
    {
        public string getName()
        {
            return "Demon Binder";
        }
    }
    public class DemonAssassin : IAssassin
    {
        public string getName()
        {
            return "Shadow Reaver";
        }
    }

}
