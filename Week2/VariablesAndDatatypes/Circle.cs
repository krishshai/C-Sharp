namespace VariablesAndDatatypes
{
    public class Circle
    {
        // A constant: fixed when the program is built, so it can never be reassigned.
        public const double PI = 3.14;

        // Stretch: area of a circle
        public double Area(double radius) => PI * radius * radius;

        // Stretch: perimeter (circumference) of a circle
        public double Perimeter(double radius) => 2 * PI * radius;
    }
}
