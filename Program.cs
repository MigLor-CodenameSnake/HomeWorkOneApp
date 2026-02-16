// See https://aka.ms/new-console-template for more information

/* Created by Lorenzo on 6/17/2024
   Namespace created using dotnet new console -n HomeWorkOneApp
   Crated new project and selected ConsoleApp(.NET Framework)
   Crated a new class file and named it ClassWorkOne.cs*/

//added using System; to the top of the file so I can use Console.WriteLine() method and other system functions. (Used a little reseach to find out how to use Console.WriteLine() method for myNumber format)
using System;

namespace HomeWorkOneApp
{
    internal class ClassWorkOne
    {


        // Made privte static lines so Main can access it (int, double, char, bool)
        private static int age = 46;
        private static double myDoubleNum = 1.75;
        private static char myLetter = 'B';
        private static bool programming = true;

        public const float PI = 3.14159f; // Declared a constant for Pi, float was used.  
        public const decimal PI_DECIMAL = 3.14159m; // Declared a constant for Pi using decimal type

   

        static void Main(string[] args)
        {
            // Print the following lines to the console using Console.WriteLine() method
            Console.WriteLine(" Hello!, My name is Lorenzo. ");
            Console.WriteLine(" My favorite color is Green. ");
            Console.WriteLine(" The Current year is 2026.");

            // Use the Privte static field declared above
            Console.WriteLine(" I am  " + age + " years old. ");
            Console.WriteLine(" My height is " + myDoubleNum + " meters. ");
            Console.WriteLine(" My favorite letter is B.");
            Console.WriteLine(" Do i like programming? " + true);

            //Constants: (PI, PI_DECIMAL)
            decimal radius = 5m; // radius for a circle
            decimal circumference =  5 * PI_DECIMAL * radius; // Calculate circumference using the constant
            Console.WriteLine(" The area of a circle with " + radius + " is: " + circumference);


            //DataType: (String, Long, Double, bool)
            {
               String txt = "Sarah.";
               Console.WriteLine(" The Person's name is " + txt);

               long myNumber = 1500000L;
               // formatting line: declare a string and use string.Format with parentheses and quotes
               string formatted = string.Format("{0:N0}", myNumber);
               Console.WriteLine(" The Population of the city is " + formatted + ".");

               double degrees = 25.5;
               //use string interpolation correctly (string, braces used inside)
               String temperature = $" The Temperature is {degrees} degrees Celsius.";
               Console.WriteLine(temperature);

                // Used Boolean data type to print a statement about being a student
                Console.WriteLine(" Is the person a student? " + true);


            }
            }
    }
}


