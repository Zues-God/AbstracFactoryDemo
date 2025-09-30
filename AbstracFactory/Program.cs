using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstracFactory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("***** Welcome to Game Angle vs Demon *****\n" +
                              "1. Angel faction\n" +
                              "2. Demon faction\n" +
                              "Please choose your factory:");
            var input = Console.ReadLine();
            ICharacterFactory factory;
            switch (input)
            {
                case "1":
                    factory = new AngelFactory();
                    break;
                case "2":
                    factory = new DemonFactory();
                    break;
                default:
                    throw new Exception("Invalid input");
            }
            var game = new GameClient(factory);
            game.Run();
        }
    }
}
