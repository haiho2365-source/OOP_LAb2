
/*
   ++++ LAB 02 ++++
   Một lớp Point gồm có 2 thuộc tính: x, y (float), là toạ độ của điểm trong hệ toạ độ Decartes.
   1/ Hãy khai báo lớp Point nói trên.
   2/ Bổ sung 3 dạng constructor: không tham số, có tham số và copy constructor.
   3/ Bổ sung phương thức ShowInfo để in thông tin của một Point dưới dạng: (x, y)
   4/ Bổ sung các phương thức sau: tính khoảng cách giữa 2 Point, kiểm tra một Point thuộc góc phần tư nào, kiểm tra 2 Point có đối xứng qua trục hoành không.
   5/ Trong hàm Main, tạo ra một List các Point và In ra một bộ 3 Point tạo thành một tam giác (chỉ cần in một bộ ba duy nhất). Phương thức này là phương thức tĩnh nằm trong lớp Program (không phải là thành viên của lớp Point). Và kiểm tra các methods trong câu 4.

*/
using class1;
using System.Runtime.InteropServices;
class Program
{
    static void Kiemtratamgiac(List<Point> p)
    {
        for (int i = 0; i < p.Count - 2; i++)
        {
            for (int j = i + 1; j < p.Count - 1; j++)
            {
                for (int k = j + 1; k < p.Count ;k++)
                {
                    Point p1 = p[i];
                    Point p2 = p[j];
                    Point p3 = p[k];

                    float vec1 = p2.X - p1.X;
                    float vec2 = p2.Y - p1.Y;
                    float vec3 = p3.X - p2.X;
                    float vec4 = p3.Y - p2.Y;

                    if (vec1*vec4 != vec2*vec3)
                    {
                        Console.WriteLine($"Triangle found by: ");
                        p1.ShowInfo();
                        p2.ShowInfo();
                        p3.ShowInfo();
                        return;
                    }
                }
            }
                
        }
           
    }
    static void Main(string[] args)
    {
        List<Point> p = new List<Point>();
        Random rnd = new Random();  
        int n = 5;
        for (int i=0; i<n; i++)
        {
            p.Add(new Point(rnd.Next(-10,0),rnd.Next(1,11)));
        }
        Point p1 = new Point();
        Point p2 = new Point(-5,-6);
        p1.ShowInfo();
        p2.ShowInfo();
        Point.PointCalculator(p1,p2);
        Point.QuadrantCheck(p1);
        Point.QuadrantCheck(p2);
        Point.Kiemtradoixung(p1,p2);
        Kiemtratamgiac(p);
    }
}
