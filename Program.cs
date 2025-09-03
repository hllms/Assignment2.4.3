namespace Assignment2._4._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the X axis");
            int xValue = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the Y axis");
            int yValue = Convert.ToInt32(Console.ReadLine());

            if (xValue == 0 || yValue == 0)
            {
                Console.WriteLine("The coordinates are on the axis or origin");
            }
            else
            {
                switch (xValue)
                {
                    case > 0:

                        switch (yValue)
                        {
                            case > 0:
                                Console.WriteLine($"The coordinate point {xValue},{yValue} lies in the First Quadrant");
                                break;
                            case < 0:
                                Console.WriteLine($"The coordinate point {xValue},{yValue} lies in the Fourth Quadrant");
                                break;
                        }
                        break;
                    case < 0:

                        switch (yValue)
                        {

                            case > 0:
                                Console.WriteLine($"The coordinate point {xValue},{yValue} lies in the Second Quadrant");
                                break;
                            case < 0:
                                Console.WriteLine($"The coordinate point {xValue},{yValue} lies in the Third Quadrant");
                                break;
                        }
                        break;
                }               
            }
        }
    }
}

