using System;

namespace FruitBasketApp
{
    // Abstract base class
    abstract class Fruit
    {
        public double Price { get; set; }
        public string Sort { get; set; }

        // Virtual method
        public virtual void Taste()
        {
            Console.WriteLine("Meyvenin dadi standartdir");
        }
    }

    // Apple class
    class Apple : Fruit
    {
        public int VitaminA { get; set; }
        public int VitaminB { get; set; }

        public override void Taste()
        {
            Console.WriteLine("Alma shirin ve xirtildayandr");
        }
    }

    // Pineapple class
    class Pineapple : Fruit
    {
        public int VitaminE { get; set; }
        public int VitaminD { get; set; }

        public override void Taste()
        {
            Console.WriteLine("Ananas turs-sirindir");
        }
    }

    // Orange class
    class Orange : Fruit
    {
        public int VitaminC { get; set; }

        public override void Taste()
        {
            Console.WriteLine("Portagal turshdur");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Basket array
            Fruit[] Basket = new Fruit[3];

            Basket[0] = new Apple
            {
                Price = 2.5,
                Sort = "Golden",
                VitaminA = 10,
                VitaminB = 5
            };

            Basket[1] = new Pineapple
            {
                Price = 4.0,
                Sort = "Tropik",
                VitaminE = 7,
                VitaminD = 3
            };

            Basket[2] = new Orange
            {
                Price = 3.0,
                Sort = "Navel",
                VitaminC = 20
            };

            // Foreach + Downcasting
            foreach (Fruit fruit in Basket)
            {
                if (fruit is Apple apple)
                {
                    Console.WriteLine($"Apple -> Price: {apple.Price}, Sort: {apple.Sort}, VitaminA: {apple.VitaminA}, VitaminB: {apple.VitaminB}");
                }
                else if (fruit is Pineapple pineapple)
                {
                    Console.WriteLine($"Pineapple -> Price: {pineapple.Price}, Sort: {pineapple.Sort}, VitaminE: {pineapple.VitaminE}, VitaminD: {pineapple.VitaminD}");
                }
                else if (fruit is Orange orange)
                {
                    Console.WriteLine($"Orange -> Price: {orange.Price}, Sort: {orange.Sort}, VitaminC: {orange.VitaminC}");
                }

                // Taste methodunu da çağırmaq olar
                fruit.Taste();
                Console.WriteLine();
            }
        }
    }
}