using ConsoleApp1.Project_1;
using ConsoleApp1.Project_3;

namespace ConsoleApp1
{
    internal class Program
    {
        #region Project 1
        //    #region Q3 - Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Parse, Parse, Convert).
        //    public static Point3D ReadPoint()
        //    {
        //        int x, y, z;
        //        while (true)
        //        {
        //            try
        //            {
        //                Console.Write("X: ");
        //                string inputX = Console.ReadLine();
        //                if (string.IsNullOrEmpty(inputX) || !int.TryParse(inputX, out x))
        //                {
        //                    Console.WriteLine("Invalid input. Please enter an integer for X.");
        //                    continue;
        //                }

        //                Console.Write("Y: ");
        //                string inputY = Console.ReadLine();
        //                if (string.IsNullOrEmpty(inputY) || !int.TryParse(inputY, out y))
        //                {
        //                    Console.WriteLine("Invalid input. Please enter an integer for Y.");
        //                    continue;
        //                }

        //                Console.Write("Z: ");
        //                string inputZ = Console.ReadLine();
        //                if (string.IsNullOrEmpty(inputZ) || !int.TryParse(inputZ, out z))
        //                {
        //                    Console.WriteLine("Invalid input. Please enter an integer for Z.");
        //                    continue;
        //                }

        //                break;
        //            }
        //            catch (Exception)
        //            {
        //                Console.WriteLine("An unexpected error occurred. Please try again.");
        //            }
        //        }

        //        return new Point3D(x, y, z);
        //    }
        //    #endregion

        //    #region Q5 - Sort and Display Points
        //    public static void SortAndDisplayPoints(Point3D[] points)
        //    {
        //        Array.Sort(points);
        //        Console.WriteLine("Sorted Points:");
        //        foreach (var point in points)
        //        {
        //            Console.WriteLine(point);
        //        }
        //    }
        //    #endregion

        //    #region Q1 - Main Entry Point
        //    public static void Main()
        //    {
        //        Console.WriteLine("Enter coordinates for Point 1 (x, y, z):");
        //        Point3D p1 = ReadPoint();

        //        Console.WriteLine("Enter coordinates for Point 2 (x, y, z):");
        //        Point3D p2 = ReadPoint();

        //        Console.WriteLine(p1);
        //        Console.WriteLine(p2);

        //        Console.WriteLine(p1 == p2 ? "Points are equal." : "Points are not equal.");

        //        Point3D[] points = new Point3D[]
        //        {
        //        new Point3D(1, 2, 3),
        //        new Point3D(3, 2, 1),
        //        new Point3D(2, 3, 1),
        //        new Point3D(1, 1, 1)
        //        };

        //        SortAndDisplayPoints(points);
        //    }
        //    #endregion
        //}

        #endregion
        #region Project 2
        //    public static void Main()
        //    {
        //        int a = 10, b = 5;

        //        Console.WriteLine($"Add({a}, {b}) = {Maths.Add(a, b)}");
        //        Console.WriteLine($"Subtract({a}, {b}) = {Maths.Subtract(a, b)}");
        //        Console.WriteLine($"Multiply({a}, {b}) = {Maths.Multiply(a, b)}");

        //        try
        //        {
        //            Console.WriteLine($"Divide({a}, {b}) = {Maths.Divide(a, b)}");
        //        }
        //        catch (DivideByZeroException ex)
        //        {
        //            Console.WriteLine(ex.Message);
        //        } 


        //    }
        #endregion
        #region PrOJECT 3 
        //I dont know if the  half answer is right or not if answer is wrong im very sorry

        static void Main(string[] args)
        {
            Duration D1 = new Duration(1, 10, 15);
            Console.WriteLine(D1.ToString());

            Duration D2 = new Duration(3600);
            Console.WriteLine(D2.ToString());

            Duration D3 = new Duration(7800);
            Console.WriteLine(D3.ToString());

            Duration D4 = new Duration(666);
            Console.WriteLine(D4.ToString());

            D3 = D1 + D2;
            Console.WriteLine(D3.ToString());

            D3 = D1 + 7800;
            Console.WriteLine(D3.ToString());

            D3 = 666 + D3;
            Console.WriteLine(D3.ToString());

            D3 = ++D1;
            Console.WriteLine(D3.ToString());

            D3 = --D2;
            Console.WriteLine(D3.ToString());

            D1 = D1 - D2;
            Console.WriteLine(D1.ToString());

            Console.WriteLine(D1 > D2);
            Console.WriteLine(D1 <= D2);
            Console.WriteLine(D1.Equals(D2));

            DateTime Obj = (DateTime)D1;
            Console.WriteLine(Obj);
        }
    }
}

    #endregion


    

