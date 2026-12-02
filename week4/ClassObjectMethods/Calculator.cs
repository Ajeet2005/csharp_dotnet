namespace ClassObjectMethods
{
    public class Calculator
    {
        // Method 1: No return value
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method 2: Returns the sum
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method 3: Optional parameter
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}