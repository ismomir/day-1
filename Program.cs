
//  Day 4)+++++++++++++++++++++

// // 1)  1 2 3 4 5 6 7 8 9 10.++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// int n = Convert.ToInt32(Console.ReadLine());
// natural(n); 

// void natural(int n)
// {
//     for (int i = 1; i <= n; i++)
//     {
//         Console.Write(i + " ");
//     }

// }

// 2) 10 9 8 7 6 5 4 3 2 1 ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
//  int n=Convert.ToInt32(Console.ReadLine());
//  raqam (n);

// void raqam (int n)
// {
//     for (int i = n; i >= 1; i--)
//         Console.Write(i + " ");
// }

// 3)  10+9+8+7+6+54+3+2+1.   +++++++++++++++++++++++++++++++++++++++++++++++++++++++++

// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(jam(n));

// int jam(int n)

// {
//     if (n <= 0)
//     {
//         return 0;
//     }
//     return n + jam(n - 1);
// }

// 4)1234  1 2 3 4+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

// int number = Convert.ToInt32(Console.ReadLine());

// PrintDigits(number);

// void PrintDigits(int n)
// {
//     if (n < 10)
//     {
//         Console.Write(n + " ");
//         return;
//     }

//     PrintDigits(n / 10);
//     Console.Write((n % 10) + " ");
// }


// 5)   1234     4+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// int cnt = Count(1234);
// Console.WriteLine(cnt);

// int Count(int n)
// {
//     int cnt = 0;
// for (int i = n; i > 0; i /= 10)
//     {
//         cnt++;

//     }
//     return cnt;

// }


// 6)1  20++++++++++++++++++++++++++++++++++++++++
int a = Convert.ToInt32(Console.ReadLine());
int b = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"All even numbers from {a} to {b} are :");
PrintEvenFor(a, b);
Console.WriteLine();

Console.WriteLine($"All odd numbers from {a} to {b} are :");
PrintOddFor(a, b);

void PrintEvenFor(int a, int b)
{
    for (int i = a; i <= b; i++)
    {
        if (i % 2 == 0)
        {
            Console.Write(i + " ");
        }
    }
}

void PrintOddFor(int a, int b)
{
    for (int i = a; i <= b; i++)
    {
        if (i % 2 != 0)
        {
            Console.Write(i + " ");
        }
    }
}



// // 1)
// Console.WriteLine("Salom");
// string text = Console.ReadLine()!;

// string lowerText = text.ToLower();

// Console.WriteLine($"{text} {text}");
// 2)
// Console.Write("");
// string firstName = Console.ReadLine()!;

// Console.Write("");
// string lastName = Console.ReadLine()!;

// Console.WriteLine($"Донишҷӯ /: {firstName} {lastName}");

// 3)
// Console.Write("Введите название любимой игры или фильма: ");
// string title = Console.ReadLine()!;

// Console.Write("Введите жанр: ");
// string genre = Console.ReadLine()!;

// Console.WriteLine($"Советую сыграть в {title} – это отличная игра в жанре {genre}!");

// 4)
// Console.Write("Введите имя: ");
// string name = Console.ReadLine()!;

// Console.WriteLine("*********");
// Console.WriteLine($"*  {name}  *");
// Console.WriteLine("*********");


// 5

// Console.Write("Введите целое число: ");
// int number = int.Parse(Console.ReadLine()!);

// int prev = number - 1;
// int next = number + 1;

// Console.WriteLine($"Предыдущее: {prev}, Следующее: {next}");

// 6)

// Console.Write("Введите год рождения: ");
// int birthYear = int.Parse(Console.ReadLine()!);

// int age = 2026 - birthYear;

// Console.WriteLine($"В 2026 году вам исполнится {age} лет.");

// 7)
// Console.Write("Сколько всего кусков пиццы: ");
// double slices = double.Parse(Console.ReadLine()!);

// Console.Write("Сколько человек за столом: ");
// int people = int.Parse(Console.ReadLine()!);

// int perPerson = (int)(slices / people);

// Console.WriteLine($"Каждому достанется по {perPerson} куска.");

// 8)

// Console.Write("Введите количество часов: ");
// int hours = int.Parse(Console.ReadLine()!);

// int minutes = hours * 60;
// int seconds = hours * 3600;

// Console.WriteLine($"В {hours} часах: {minutes} минут или {seconds} секунд.");

// 9)
// Console.Write("Введите цену одного товара: ");
// double price = double.Parse(Console.ReadLine()!);

// Console.Write("Введите количество штук: ");
// int quantity = int.Parse(Console.ReadLine()!);

// double total = price * quantity;

// Console.WriteLine($"Итого к оплате: {total}");

// 10)
// Console.Write("Введите число a: ");
// int a = int.Parse(Console.ReadLine()!);

// Console.Write("Введите число b: ");
// int b = int.Parse(Console.ReadLine()!);

// int temp = a;
// a = b;
// b = temp;

// Console.WriteLine($"Теперь a = {a}, а b = {b}");

// int max = int.MaxValue;
// int min = int.MinValue;


// day2

// 1)
// int max = 0;

// while (true)
// {
//     int number = Convert.ToInt32(Console.ReadLine());

//     if (number == 0)
//     {
//         break;
//     }

//     if (number > max)
//     {
//         max = number;
//     }
// }

// Console.WriteLine(max);

// 2)

// double a = Convert.ToDouble(Console.ReadLine());
// int n = Convert.ToInt32(Console.ReadLine());

// double sum = 1;
// double zarb = 1;

// for (int i = 1; i <= n; i++)
// {
//     zarb *= a;
//     sum += zarb;
// }

// Console.WriteLine(sum);

// 3)

// int sum = 0;
// int kol = 0;

// while (true)
// {
//     int number = Convert.ToInt32(Console.ReadLine());

//     if (number == 0)
//     {
//         kol++;
//         if (kol == 2)
//         {
//             break;
//         }
//     }
//     else
//     {
//         kol = 0;
//         sum += number;
//     }
// }

// Console.WriteLine(sum);

// 4)

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// string answer = "NO";

// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());

//     if (i > 0)
//     {
//         if (arr[i] > 0 && arr[i - 1] > 0)
//         {
//             answer = "YES";
//         }
//         if (arr[i] < 0 && arr[i - 1] < 0)
//         {
//             answer = "YES";
//         }
//     }
// }

// Console.WriteLine(answer);

// 5)

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < arr.Length; i++)
// {
//     int count = 0;

//     for (int j = 0; j < arr.Length; j++)
//     {
//         if (arr[i] == arr[j])
//         {
//             count++;
//         }
//     }

//     if (count > 1)
//     {
//         Console.Write(arr[i] + " ");
//     }
// }

// 6)

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int min = arr[0];

// for (int i = 1; i < arr.Length; i++)
// {
//     if (arr[i] < min)
//     {
//         min = arr[i];
//     }
// }

// Console.WriteLine(min);

// 7)

// int count = 0;
// int sum = 0;

// while (true)
// {
//     Console.WriteLine("Give a number:");
//     int number = Convert.ToInt32(Console.ReadLine());

//     if (number == 0)
//     {
//         break;
//     }

//     count++;
//     sum += number;
// }

// Console.WriteLine("Sum of numbers: " + sum);
// Console.WriteLine("Count of numbers: " + count);

// 8)

// string text = Console.ReadLine()!;

// int sum = 0;
// int product = 1;
// string sumText = "";
// string productText = "";

// for (int i = 0; i < text.Length; i++)
// {
//     int digit = Convert.ToInt32(text[i].ToString());

//     sum += digit;
//     product *= digit;

//     if (i > 0)
//     {
//         sumText += "+";
//         productText += "*";
//     }

//     sumText += digit;
//     productText += digit;
// }

// Console.WriteLine(sumText + "=" + sum);
// Console.WriteLine(productText + "=" + product);

// 9)
// string text = Console.ReadLine()!;

// for (int i = text.Length - 1; i >= 0; i--)
// {
//     Console.Write(text[i]);
// }

// 10)
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < arr.Length; i++)
// {
//     int divisors = 0;

//     for (int j = 1; j <= arr[i]; j++)
//     {
//         if (arr[i] % j == 0)
//         {
//             divisors++;
//         }
//     }

//     if (divisors != 2)
//     {
//         Console.Write(arr[i] + " ");
//     }
// }

// ++++++++++++++++++++++++++++++
// day 3

// 1)
// int n = Convert.ToInt32(Console.ReadLine());

// int evenCount = 0;
// int oddCount = 0;
// int digitCount = 0;
// int sumDigit = 0;

// while (n > 0)
// {
//     int digit = n % 10;

//     if (digit % 2 == 0)
//     {
//         evenCount++;
//     }
//     else
//     {
//         oddCount++;
//     }

//     digitCount++;
//     sumDigit += digit;

//     n = n / 10;
// }

// Console.WriteLine("Even:" + evenCount);
// Console.WriteLine("Odd:" + oddCount);
// Console.WriteLine("Digit:" + digitCount);
// Console.WriteLine("Sum:" + sumDigit);

// 2)

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine("Add:" + Add(a, b));
// Console.WriteLine("Subtract:" + Subtract(a, b));
// Console.WriteLine("Multiply:" + Multiply(a, b));
// Console.WriteLine("Division:" + Division(a, b));

// int Add(int a, int b)
// {
//     return a + b;
// }

// int Subtract(int a, int b)
// {
//     return a - b;
// }

// int Multiply(int a, int b)
// {
//     return a * b;
// }

// int Division(int a, int b)
// {
//     return a / b;
// }

// 3)

// int n = Convert.ToInt32(Console.ReadLine());

// int minDigit = MinDigit(n);
// int maxDigit = MaxDigit(n);

// Console.WriteLine(minDigit + " + " + maxDigit + " = " + (minDigit + maxDigit));

// int MinDigit(int n)
// {
//     int min = 9;

//     while (n > 0)
//     {
//         int digit = n % 10;
//         if (digit < min)
//         {
//             min = digit;
//         }
//         n = n / 10;
//     }

//     return min;
// }

// int MaxDigit(int n)
// {
//     int max = 0;

//     while (n > 0)
//     {
//         int digit = n % 10;
//         if (digit > max)
//         {
//             max = digit;
//         }
//         n = n / 10;
//     }

//     return max;
// }


//  4)
// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(Pow(x, y));

// int Pow(int x, int y)
// {
//     int result = 1;

//     for (int i = 0; i < y; i++)
//     {
//         result *= x;
//     }

//     return result;
// }

// 5)
// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());

// Swap(ref x, ref y);

// Console.WriteLine("x = " + x);
// Console.WriteLine("y = " + y);

// void Swap(ref int a, ref int b)
// {
//     int temp = a;
//     a = b;
//     b = temp;
// }

// 6)

// int x = Convert.ToInt32(Console.ReadLine());

// Divisors(x);

// int Divisors(int x)
// {
//     int count = 0;

//     for (int i = 1; i <= x; i++)
//     {
//         if (x % i == 0)
//         {
//             Console.Write(i + " ");
//             count++;
//         }
//     }

//     return count;
// }

// 7)

// int[] arr = new int[] { 1, 2, 3 };
// int value = 5;

// IncrementArrayElements(arr, ref value);

// Console.Write("[" + arr[0]);
// for (int i = 1; i < arr.Length; i++)
// {
//     Console.Write(", " + arr[i]);
// }
// Console.WriteLine("]");

// void IncrementArrayElements(int[] arr, ref int value)
// {
//     for (int i = 0; i < arr.Length; i++)
//     {
//         arr[i] += value;
//     }
// }


// 8)
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// int d = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(MinNumber(a, b, c, d));

// int MinNumber(int a, int b, int c, int d)
// {
//     int min = a;

//     if (b < min)
//     {
//         min = b;
//     }

//     if (c < min)
//     {
//         min = c;
//     }

//     if (d < min)
//     {
//         min = d;
//     }

//     return min;
// }

// 9)

// int val1 = Convert.ToInt32(Console.ReadLine());
// int val2 = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(Min(val1, val2));

// int Min(int val1, int val2)
// {
//     if (val1 < val2)
//     {
//         return val1;
//     }
//     else
//     {
//         return val2;
//     }
// }

// 10)

// int val1 = Convert.ToInt32(Console.ReadLine());
// int val2 = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(Max(val1, val2));

// int Max(int val1, int val2)
// {
//     if (val1 > val2)
//     {
//         return val1;
//     }
//     else
//     {
//         return val2;
//     }
// }
// +++++++++++++++++
// int number = Convert.ToInt32(Console.ReadLine());

// int sum = SumOfDigits(number);
// Console.WriteLine("Sum of digits: " + sum);


// int SumOfDigits(int a)
// {
//     int sum = 0;

//     for (int i=a; i > 0; i /= 10)
//     {
//         sum += a % 10;
//         a /= 10;
//     }

//     return sum;
// }

//  факториал

// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Factorial(a));

// int Factorial(int a)
// {
//     int sum = 1;

//     for (int i = 1; i <= a; i++)
//     {
//         sum *= i;
//     }

//     return sum;
// }

// забег ++++++++++++++++++++++

// int time1 = Convert.ToInt32(Console.ReadLine());
// int time2 = Convert.ToInt32(Console.ReadLine());    
// Console.WriteLine(IsFaster(time1, time2));


// int IsFaster(int time1, int time2)
// {
//     if (time1 < time2)
//     {
//         return time1;
//     }
//     else
//     {
//         return time2;
//     }
// }   


// температура +++++++++++++++++++++++




