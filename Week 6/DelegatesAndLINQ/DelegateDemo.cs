namespace DelegatesAndLINQ
{
    // ---- Part 1: Calculate ----
    public delegate int Calculate(int a, int b);

    public static class Calculator
    {
        public static int Add(int a, int b) => a + b;

        public static int Subtract(int a, int b) => a - b;
    }

    // ---- Part 2: DiscountStrategy ----
    public delegate double DiscountStrategy(double price);

    public static class Discount
    {
        public static double FestivalDiscount(double price) => price * 0.80;   // 20% off

        public static double SeasonalDiscount(double price) => price * 0.90;   // 10% off

        public static double NoDiscount(double price) => price;                // discount chaina
    }

    public static class Pricing
    {
        // Kun discount lagaune bhanne kura parameter bata aaucha
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);
    }
}