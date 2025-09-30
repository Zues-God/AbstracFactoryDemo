using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstracFactory
{
    public class GameClient
    {
        public readonly ICharacterFactory characterFactory;
        public GameClient(ICharacterFactory factory)
        {
            characterFactory = factory;
        }
        public void Run()
        {
            var tank = characterFactory.CreateTank();
            var healer = characterFactory.CreateHealer();
            var mage = characterFactory.CreateMage();
            var summoner = characterFactory.CreateSummoner();
            var assassin = characterFactory.CreateAssassin();
            Console.WriteLine("Your factory:");
            Console.WriteLine($"Tank: {tank.getName()}");
            Console.WriteLine($"Healer: {healer.getName()}");
            Console.WriteLine($"Mage: {mage.getName()}");
            Console.WriteLine($"Summoner: {summoner.getName()}");
            Console.WriteLine($"Assassin: {assassin.getName()}");
        }
    }
}
