using System;
using System.Data;
namespace Overloading
{
    class Shape
    {
        //Calculate the area of square
       public static double CalculateArea(int side)
        {
            return Math.Pow(side, 2);
        }

        //calculate the area or rectangle
        public static double CalculateArea(int length, int width)
        {
            return length * width;
        }

        //calculate the area of circle

        public static double CalculateArea(double radius)
        {
            return Math.PI * Math.Pow(radius, 2);
        }

        /*TODO: create method for formatting result object
         * {result:}
         * how n to return variable with dynamic type in C#
         */

        public static double FormatResult(double result, int decimalPlace = 2)
        {
            return Math.Round(result, decimalPlace);
        }

    }

    class Program
    {
        public static void Main(string[] args)
        {
            var circleArea = Shape.FormatResult(Shape.CalculateArea(radius: 5)); //named argument // var type; type inferred at run-time
            double squareArea = Shape.CalculateArea(5);
            double rectangleArea = Shape.FormatResult(Shape.CalculateArea(5, 7));

            Console.WriteLine($"Circle: {circleArea}, Square: {squareArea}, rectangle: {rectangleArea}");
        }
    }
}