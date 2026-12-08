// int max = 0;

// while (true)
// {
//     int a = Convert.ToInt32(Console.ReadLine());
//     if (a == 0)
//     {
//      break;
//     }    
//     if (a > max)
//     {
//      max = a;
//     }    
// }
// Console.WriteLine(max);

// 2)
// double a = Convert.ToDouble(Console.ReadLine());
// int n = Convert.ToInt32(Console.ReadLine());

// double sum = 1;
// double d = 1;

// for (int i = 1; i <= n; i++)
// {
//     d = d * a;
//     sum = sum + d;
// }

// Console.WriteLine(sum);

// 3)
// int sum = 0;
// int cnt = 0;

// while (true)
// {
//     int a = Convert.ToInt32(Console.ReadLine());

//     if (a == 0)
//     {
//         cnt++;
//         if (cnt == 2)
//         {
//             break;
//         }
//     }
//     else
//     {
//         cnt = 0;
//         sum = sum + a;
//     }
// }

// Console.WriteLine(sum);

// 4)
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// string c = "NO";

// for (int i = 1; i < a; i++)
// {
//     int r = Convert.ToInt32(Console.ReadLine());

//     if ((b > 0 && r > 0) || (b < 0 && r < 0))
//     {
//         c = "YES";
//     }
//     b = r;
// }

// Console.WriteLine(c);

// 5)
// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     for (int j = i + 1; j < n; j++)
//     {
//         if (a[i] > a[j])
//         {
//             int temp = a[i];
//             a[i] = a[j];
//             a[j] = temp;
//         }
//     }
// }

// for (int i = 0; i < n; i++)
// {
//     if ((i > 0 && a[i] == a[i - 1]) || (i < n - 1 && a[i] == a[i + 1]))
//     {
//         Console.Write($"{a[i]} ");
//     }
// }

// 6)
// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// int min = a[0];

// for (int i = 1; i < n; i++)
// {
//     if (a[i] < min)
//     {
//         min = a[i];
//     }
// }

// Console.WriteLine(min);

// 7)
// int sum = 0;
// int cnt = 0;

// while (true)
// {
//     Console.WriteLine("Give a number:");
//     int a = Convert.ToInt32(Console.ReadLine());

//     if (a == 0)
//     {
//         break;
//     }

//     sum = sum + a;
//     cnt++;
// }

// Console.WriteLine($"Sum of numbers: {sum}");
// Console.WriteLine($"Count of numbers: {cnt}");

// 8)
// int n = Convert.ToInt32(Console.ReadLine());

// int a = n / 100;
// int b = (n / 10) % 10;
// int c = n % 10;

// int sum = a + b + c;
// int prod = a * b * c;

// Console.WriteLine($"{a}+{b}+{c}={sum}");
// Console.WriteLine($"{a}*{b}*{c}={prod}");

// 9)
// int n = Convert.ToInt32(Console.ReadLine());

// int a = n / 10000;
// int b = (n / 1000) % 10;
// int c = (n / 100) % 10;
// int d = (n / 10) % 10;
// int e = n % 10;

// Console.WriteLine($"{e}{d}{c}{b}{a}");

// 10)
// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     int cnt = 0;

//     for (int j = 1; j <= a[i]; j++)
//     {
//         if (a[i] % j == 0)
//         {
//             cnt++;
//         }
//     }

//     if (cnt != 2)
//     {
//         Console.Write($"{a[i]} ");
//     }
// }