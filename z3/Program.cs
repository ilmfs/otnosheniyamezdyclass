using System;

namespace z3
{
    abstract class OfficeEquipment
    {
        public string Model { get; }
        protected OfficeEquipment(string model)
        {
            Model = model;
        }
    }
    interface IPrinter
    {
        void Print();
    }
    interface IScanner
    {
        void Scan();
    }
    class LaserPrinter : OfficeEquipment, IPrinter
    {
        public LaserPrinter(string model) : base(model) { }
        public void Print()
        {
            Console.WriteLine($"принтер {Model} печатает документ...");
        }
    }
    class DocumentScanner : OfficeEquipment, IScanner
    {
        public DocumentScanner(string model) : base(model) { }
        public void Scan()
        {
            Console.WriteLine($"сканер {Model} сканирует документ...");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            OfficeEquipment[] equipment =
            {
                new LaserPrinter("HP LaserJet 1020"),
                new DocumentScanner("Canon ScanMate 200"),
                new LaserPrinter("Brother HL-1212"),
                new DocumentScanner("Epson Perfection V19")
            };
            Console.WriteLine("найденные сканеры:\n");
            foreach (var item in equipment)
            {
                if (item is IScanner scanner)
                {
                    Console.WriteLine($"модель: {item.Model}");
                    scanner.Scan();
                }
            }
            Console.ReadLine();
        }
    }
}
