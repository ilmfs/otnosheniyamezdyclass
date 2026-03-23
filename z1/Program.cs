using System;

namespace z1
{
    abstract class DeliveryMethod
    {
        public abstract void Deliver();
    }
    class Courier : DeliveryMethod
    {
        public override void Deliver()
        {
            Console.WriteLine("курьер доставит товар по указанному адресу");
        }
    }
    class Pickup : DeliveryMethod
    {
        public override void Deliver()
        {
            Console.WriteLine("товар можно забрать в пункте самовывоза");
        }
    }
    class Post : DeliveryMethod
    {
        public override void Deliver()
        {
            Console.WriteLine("товар отправлен почтой");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryMethod[] methods =
            {
                new Courier(),
                new Pickup(),
                new Post()
            };
            foreach (var method in methods)
            {
                method.Deliver();
            }
            Console.ReadLine();
        }
    }
}
