//Task1:
// int cnt = 0;
// for (; ; )
// {
//     int a = int.Parse(Console.ReadLine());
//     if(a == 0)
//     {
//         break;
//     }
//     else if (a >= cnt)
//     {
//         cnt = a;
//     }
// }
// System.Console.WriteLine(cnt);


//Task4:
// int a = int.Parse(Console.ReadLine());
// int b = int.Parse(Console.ReadLine());
// int c = int.Parse(Console.ReadLine());
// int d = int.Parse(Console.ReadLine());
// if(a == b || a == c || a == d)
// {
//     System.Console.WriteLine("Yes");
// }
// else if(b == a || b == c || b == d)
// {
//     System.Console.WriteLine("Yes");
// }
// else if(c == a || c == b || c == d)
// {
//     System.Console.WriteLine("Yes");
// }
// else if(b == a || d == b || d == c)
// {
//     System.Console.WriteLine("Yes");
// }
// else
// {
//     System.Console.WriteLine("No");
// }


//Task7:
// System.Console.WriteLine("Give a number:");
// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Give a number:");
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Give a number:");
// int c = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Give a number:");
// int d = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Give a number:");
// int e = Convert.ToInt32(Console.ReadLine());
//     if (a != 0 || b != 0 || d != 0 || c != 0 || e != 0)
//     {
//       System.Console.WriteLine($"Sum of numbers: {a+b+c+d+e}");
//     } 
//     else
//     {
//         System.Console.WriteLine($"0 was detected");
//     }


//Task8:
// int a = Convert.ToInt32(Console.ReadLine());
// int b = a / 100;
// int c = a / 10 % 10;
// int d = a % 10;
// System.Console.WriteLine($"{b}+{c}+{d}={b+c+d}");
// System.Console.WriteLine($"{b}*{c}*{d}={b*c*d}");


//Task9:
// int a = Convert.ToInt32(Console.ReadLine());
// int b = a  % 10;
// int c = a / 10 % 10;
// int d = a / 100 % 10;
// int e = a / 1000 % 10;
// int f = a / 10000 % 10;
// System.Console.WriteLine($"{b}{c}{d}{e}{f}");


//Task10:
// int[] ints = { 5, 9, 6, 4, 7, 8, 3, 11, 15, 13 };
// foreach (var item in ints)
// {
//     var a = 0;
//     for (int i = 1; i <= item; i++)
//     {
//         if (item % i == 0) a++;
//     }
//     if (a != 2) System.Console.Write(item+" ");
// }