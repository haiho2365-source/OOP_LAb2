using System.Data;

namespace class1
{
    public class Point
    {
        private float x;
        private float y;



        public Point()
        {
            X = 5;
            Y = 10;
        }
        public Point(float _x, float _y)
        {
            X = _x;
            Y = _y;
        }
        public Point(Point origin)
        {
            X = origin.X;
            Y = origin.Y;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Point({X}, {Y})");
        }

        public static void PointCalculator(Point p1, Point p2)
        {
          float  cal = (float)Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            Console.WriteLine(cal); 
        }

        public static void QuadrantCheck(Point p1)
        {
            if (p1.X>0 && p1.Y>0)
            { 
            Console.WriteLine("Quadrant I");
            }
            else if (p1.X < 0 && p1.Y > 0)
            {
                Console.WriteLine("Quadrant II");
            }
            else if (p1.X < 0 && p1.Y < 0)
            {
                Console.WriteLine("Quadrant III");
            }
            else if (p1.X > 0 && p1.Y < 0)
            {
                Console.WriteLine("Quadrant IV");
            }

        }

        public static void Kiemtradoixung(Point p1, Point p2)
        {
            if (p1.X==p2.X && p1.Y==-(p2.Y))
            {
                Console.WriteLine("Doi Xung qua truc Ox");
            }
            else
            {
                Console.WriteLine("khong doi xung qua truc Ox");
            }
        }
        public float X { get => x; set => x = value; }
        public float Y { get => y; set => y = value; }

    }
}

