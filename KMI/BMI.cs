
namespace BMI
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter your weight in kg: ");
            double weight = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter your height in meters: ");
            double height = Convert.ToDouble(Console.ReadLine());

            double bmi = weight / Math.Pow(height / 100.0, 2);
            
            Console.WriteLine($"Your BMI is: {bmi:F2}");
            Console.WriteLine($"Your category is: {GetCategory(bmi)}");

            static string GetCategory(double bmi) => bmi switch
            {
            < 18.5 => "Underweight",
            < 25.0 => "Normal weight",
            < 30.0 => "Overweight",
            _      => "Obese"
            };
        }
    }
}