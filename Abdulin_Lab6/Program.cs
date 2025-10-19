//int x = 5;
//int y = x / 0;
//Console.WriteLine(y);
//Console.WriteLine("end");

//try
//{
//    int x = 5;
//    int y = x / 0;
//    Console.WriteLine(y);
//}
//catch
//{
//    Console.WriteLine("Возникло исключение");
//}
//finally
//{
//    Console.WriteLine("Блок финали");
//}
//Console.WriteLine("Конец");

//try
//{
//    int x = Convert.ToInt32(Console.ReadLine());
//    int y = x / 0;
//    Console.WriteLine($"результат: {y}");
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"Ошибка {ex.Message}");
//Console.WriteLine("Конец");

/*
 * KALCULATOR + ZAD1!!!!!!!
 * 
 */
//}
//while (true)
//{
//    Console.Write("введите первое число: ");
//    double number1 = Convert.ToDouble(Console.ReadLine());
//    Console.Write("введите второе число: ");
//    double number2 = Convert.ToDouble(Console.ReadLine());
//    Console.Write("введите операцию (+, -, *, /, ^) или exit для выхода: ");
//    string? op = Console.ReadLine();
//    double result = 0;

//    if (op == "exit")
//    {
//        Console.WriteLine("Работа калькулятора завершена.");
//        break;
//    }

//    try
//    {
//        switch (op)
//        {
//            case "+": result = Add(number1, number2); break;
//            case "-": result = Subtract(number1, number2); break;
//            case "*": result = Multiply(number1, number2); break;
//            case "/": result = Divide(number1, number2); break;
//            case "^": result = Power(number1, number2); break;
//            default:
//                Console.WriteLine("неизвестная операция");
//                continue;
//        }
//        Console.WriteLine("Результат: " + result);
//    }
//    catch (FormatException)
//    {
//        Console.WriteLine("Ошибка ввода");
//    }
//    catch (DivideByZeroException ex)
//    {
//        Console.WriteLine($"Ошибка: {ex.Message}");
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
//    }
//}

//static double Add(double a, double b)
//{
//    return a + b;
//}
//static double Subtract(double a, double b)
//{
//    return a - b;
//}
//static double Multiply(double a, double b)
//{
//    return a * b;
//}
//static double Divide(double a, double b)
//{
//    if (b == 0)
//        throw new DivideByZeroException("Нельзя делить на ноль");
//    return a / b;
//}
//static double Power(double a, double b)
//{
//    return Math.Pow(a, b);
//}



//} 
//int numbers = 12;
//Console.WriteLine(numbers.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());

//int count = int.Parse("abc");

//Console.Write("Какой максимальный балл по дисциплинам? ");
//string? input = Console.ReadLine();
//if (int.TryParse(input, out int count))
//{
//    Console.WriteLine($" Это {count} баллов.");
//}
//else
//{
//    Console.WriteLine("Некорректный ввод.");
//}

//Console.Write("Введите сумму: ");
//string? amount = Console.ReadLine();
//try
//{
//    decimal amountValue = decimal.Parse(amount);
//}
//catch (FormatException) when (amount.Contains("$"))
//{
//    Console.WriteLine("В суммах нельзя использовать знак доллора!");
//}
//catch (FormatException)
//{
//    Console.WriteLine("Суммы должны содержать только цифры!");
//}

//try
//{
//    checked
//    {
//        int x = int.MaxValue - 1;
//        Console.WriteLine($"Initial value: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//    }
//}
//catch (OverflowException)
//{
//    Console.WriteLine("The code overflowed but I caught the exception.");
//}

//static double Add(double a, double b)
//{
//    return a + b;
//}
//double a = 4.5;
//double b = 2.5;
//double answer = Add(a, b);
//Console.WriteLine($"{a} + {b} = {answer}");
//Console.WriteLine("Нажмите ENTER чтобы продолжить.");
//Console.ReadLine();

/*
 * ZAD2
 */
//static double Main(double a, double b)
//{
//    return a + b;
//}
//double a = 4.5;
//double b = 2.5;
//double answer = Main(a, b);
//Console.WriteLine($"{a} + {b} = {answer}");
//Console.WriteLine("Нажмите ENTER чтобы продолжить.");
//Console.ReadLine();

/*
 * ZAD3
 */
//Console.Write("Введите делимое: ");
//int num1 = int.Parse(Console.ReadLine());
//Console.Write("Введите делитель: ");
//int num2 = int.Parse(Console.ReadLine());
//switch (num2)
//{
//    case 0:
//        Console.Write("На ноль делить нельзя. Повторите ввод делителя: ");
//        int num3 = int.Parse(Console.ReadLine());
//        double res1 = num1 / num3;
//        Console.WriteLine(res1);
//        break;
//    default:
//        double res2 = num1 / num2;
//        Console.WriteLine(res2);
//        break;
//}
/*
 * ZAD4
 */
//while (true)
//{
//    try
//    {
//        Console.Write("Введите целое число: ");
//        int num = int.Parse(Console.ReadLine());
//        return num;
//    }
//    catch (FormatException)
//    {
//        Console.WriteLine("Ошибка ввода! Введите корректные числа.");
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Ошибка ввода: {ex.Message} Введите корректные числа.");
//    }
//}
/*
 * ZAD5
 */
while (true)
{
    Console.Write("Введите первое число: ");
    if (!double.TryParse(Console.ReadLine(), out double number1)) // Исправлена ошибка: формат
    {
        Console.WriteLine("Ошибка: некорректный ввод первого числа");
        continue;
    }

    Console.Write("Введите второе число: ");
    if (!double.TryParse(Console.ReadLine(), out double number2)) // Исправлена ошибка: формат
    {
        Console.WriteLine("Ошибка: некорректный ввод второго числа");
        continue;
    }

    Console.Write("Введите операцию (+, -, *, /, ^) или exit: ");
    string op = Console.ReadLine();
    double result = 0;

    if (op == "exit")
    {
        Console.WriteLine("Работа калькулятора завершена.");
        break;
    }

    try
    {
        switch (op)
        {
            case "+": result = number1 + number2; break; // Исправлено: записываем в result
            case "-": result = number1 - number2; break;
            case "*": result = number1 * number2; break;
            case "/":
                if (number2 == 0) // Исправлено: добавлена проверка деления на ноль
                {
                    Console.WriteLine("Ошибка: деление на ноль!");
                    continue;
                }
                result = number1 / number2;
                break;
            case "^": result = Math.Pow(number1, number2); break;
            default:
                Console.WriteLine("Неизвестная операция");
                continue;
        }
        Console.WriteLine("Результат: " + result);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
    }
}




