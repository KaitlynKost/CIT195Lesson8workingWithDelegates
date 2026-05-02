namespace workingWithDelegates
{
    public class MathSolutions
    {
        /*public double GetSum(double x, double y)
        {
            return x + y;
        }*/
        /*public double GetProduct(double a, double b)
        {
            return a * b;
        }*/
        public void GetSmaller(double a, double b)
        {
            if (a < b)
                Console.WriteLine($" {a} is smaller than {b}");
            else if (b < a)
                Console.WriteLine($" {b} is smaller than {a}");
            else
                Console.WriteLine($" {b} is equal to {a}");
        }
        public delegate void compareDelegate(double x, double y);
        static void Main(string[] args)
        {
            // create a class object
            MathSolutions answer = new MathSolutions();
            Random r = new Random();
            double num1 = Math.Round(r.NextDouble() * 100);
            double num2 = Math.Round(r.NextDouble() * 100);

            //action delegate
            Action<double, double> calcSum = delegate (double x, double y) { Console.WriteLine($"Result calculated | {x} + {y} = {x + y}"); };
            //func delegate
            Func<double, double, double> calcProduct = delegate (double x, double y) { return (x * y); };
            //custom delegate
            compareDelegate compareNumbers = new compareDelegate(answer.GetSmaller);

            calcSum(num1, num2);
            Console.WriteLine($"Result calculated | {num1} * {num2} = {calcProduct(num1, num2)}");
            compareNumbers(num1, num2);
        }
    }
}