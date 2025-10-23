using System;

namespace PowerExtensionPractice
{
    
    public static class IntExtensions
    {
        
        public static int Power(this int number, int exponent)
        {
            int result = 1;
            for (int i = 0; i < exponent; i++)
            {
                result *= number;
            }
            return result;
        }
    }
    //bir az AI desteyi ile yazdim deyim
   
    public class MathHelper
    {
        public int Square(int x)
        {
            return x.Power(2);
        }

        public int Cube(int x)
        {
            return x.Power(3);
        }

        public void ShowInfo(int number, int exponent)
        {
            Console.WriteLine($"{number}^{exponent} = {number.Power(exponent)}");
        }
    }

   
    public class Student
    {
        public string Name { get; set; }
        public int FavoriteNumber { get; set; }

        public void ShowFavoritePower(int exponent)
        {
            Console.WriteLine($"{Name} üçün {FavoriteNumber}^{exponent} = {FavoriteNumber.Power(exponent)}");
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Extension Method Praktikası ===\n");

           
            int number = 4;
            int exponent = 3;
            Console.WriteLine($"{number}^{exponent} = {number.Power(exponent)}");

           
            MathHelper helper = new MathHelper();
            helper.ShowInfo(5, 2);
            helper.ShowInfo(2, 5);

            
            Student st1 = new Student { Name = "Aysel", FavoriteNumber = 3 };
            Student st2 = new Student { Name = "Murad", FavoriteNumber = 7 };

            st1.ShowFavoritePower(4);
            st2.ShowFavoritePower(2);

            Console.WriteLine("\nProgram bitdi ");
        }
    }
}


