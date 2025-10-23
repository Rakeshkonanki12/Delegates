/*using System;

public delegate void MyDelegate(string message);
class progarm
{
    static void ShowMessage(String msg)
    {
        Console.WriteLine("Message:" + msg);
    }
    static void Main()
    {
        MyDelegate ds = ShowMessage;
        ds("Hello");

    }
}

using System;
public delegate int Mathoperation(int a, int b);
public class  progarm
{
    static int Addition(int a, int b)=> a + b;
    static int Multiply(int a, int b)=> a * b;
    static void Main()
    {
        Mathoperation mo = Addition;
        Mathoperation mo1 = Multiply;
        Console.WriteLine("Addition:" + mo(20, 10));
        Console.WriteLine("Multiplication:" + mo1(20, 10));
    }
}

using System;
public delegate void MyDelegate();
class progarm
{
        static void Method1()
    {
        Console.WriteLine("This is Method1");
    }
    static void Method2()
    {
        Console.WriteLine("This is Method2");
    }
    static void Main()
    {
        MyDelegate del1 = Method1;
        MyDelegate del2 = Method2;
        MyDelegate del3 = del1 + del2;
        del3();
        Console.WriteLine("After removing method1");
        del3 = del3 - del1;
        del3();
    }
}

using System;
delegate void Calculator(int x, int y);
public class  program
{
    public static void add(int a, int b)
    {
        Console.WriteLine(a + b);
    }
    public static void mul(int a, int b)
    {
        Console.WriteLine(a * b);
    }
    static void Main(string[] args)
    {
        Calculator calc = new Calculator(add);
        calc += new Calculator(mul);
        calc(20, 30);
        Console.ReadLine();
    }
}
*/
/*
using System;
public delegate void Calculator(int x, int y);
public class progarm
{
    public static void add(int a, int b)
    {
        Console.WriteLine(a + b);

    }
    public static void mul(int a, int b)
    {
        Console.WriteLine(a * b);

    }
    static void Main(string[] args)
    {
        Calculator calc = new Calculator(add);
        calc += new Calculator(mul);
        calc(20, 30);
        Console.ReadLine();
    }
}
*/
/*
using System;
namespace lambdaExpressions
{
    class progarm
    {
        delegate int square(int num);
        static void Main(string[] args)
        {
            square GetSquare = x => x * x;
            int j = GetSquare(5);
            Console.WriteLine("Square:" + j);
        }
    }
}
*/
using System;
namespace anonymousmethods
{
    class program
    {
        public delegate void anonymousfun();
        static void Main(string[] args)
        {
            anonymousfun fun = delegate ()
            {
                Console.WriteLine("This is an anonymous method");
            };
            fun();
        }
    }
}