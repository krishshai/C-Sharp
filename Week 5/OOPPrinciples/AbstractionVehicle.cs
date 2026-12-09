namespace OOPPrinciples.AbstractionDemo
{
    public abstract class Vehicle
    {
        // abstract: body chaina, child le lekhnai parcha
        public abstract void StartEngine();
        public abstract void StopEngine();

        // normal method: sabai child le share garchan
        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    public class Car : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started: vroom!");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped.");
        }
    }

    public class Bike : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started: brum-brum!");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped.");
        }
    }
}