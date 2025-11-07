/*
 * ZAD1
 */
//namespace MathLibrary
//{
//    public class MathTools
//    {
//        public int Add(int a, int b)
//        {
//            return a + b;
//        }

//        public int Multiply(int a, int b)
//        {
//            return a * b;
//        }
//    }
//}
/*
 * ZAD2
 */
//using System;
//using HtmlAgilityPack;

//class Program1
//{
//    static void Main()
//    {
//        string url = "https://example.com";
//        var web = new HtmlWeb();
//        HtmlDocument doc = web.Load(url);

//        var titleNode = doc.DocumentNode.SelectSingleNode("//title");
//        if (titleNode != null)
//        {
//            Console.WriteLine("Заголовок страницы: " + titleNode.InnerText);
//        }
//        else
//        {
//            Console.WriteLine("Заголовок <title> не найден.");
//        }
//    }
//}
/*
 * ZAD3
 */
//using System;

//public delegate void Logger(string message);

//class Program1
//{
//    public static void LogToConsole(string message)
//    {
//        Console.WriteLine(message);
//    }

//    static void Main()
//    {
//        Logger log = LogToConsole;
//        log("Сообщение через делегат!");
//    }
//}
/*
 * ZAD4
*/
//class Thermometer
//{

//    public event Action TemperatureTooHigh;

//    public void Measure(int value)
//    {
//        Console.WriteLine($"Измеренная температура: {value}");
//        if (value > 100)
//        {
//            TemperatureTooHigh?.Invoke();
//        }
//    }
//}

//class Program1
//{
//    static void Main()
//    {
//        Thermometer t = new Thermometer();

//        t.TemperatureTooHigh += () =>
//        {
//            Console.WriteLine("ВНИМАНИЕ: Температура превышена!");
//        };

//        t.Measure(90);  
//        t.Measure(120); 
//    }
//}
/*
 * ZAD5
 */
//class Program1
//{
//    static void PrintLength(string? input)
//    {
//        if (input != null)
//        {
//            Console.WriteLine($"Длина строки: {input.Length}");
//        }
//        else
//        {
//            Console.WriteLine("Строка отсутствует");
//        }
//    }

//    static void Main()
//    {
//        PrintLength("Пример"); 
//        PrintLength(null);     
//    }
//}
/*
 * ZAD6
 */
//using Newtonsoft.Json;

//public class SmartLight2
//{
//    public bool IsOn { get; set; }
//    public int Brightness { get; set; }

//    public event Action OnStateChanged;

//    public void Toggle()
//    {
//        IsOn = !IsOn;
//        OnStateChanged?.Invoke(); 
//    }
//}

//class Program1
//{
//    static void Main()
//    {
//        var lamp = new SmartLight2 { IsOn = false, Brightness = 80 };

//        lamp.OnStateChanged += () =>
//        {
//            Console.WriteLine(lamp.IsOn ? "Свет включён" : "Свет выключён");
//        };

//        lamp.Toggle(); 
//        lamp.Toggle(); 

//        string json = JsonConvert.SerializeObject(lamp);
//        Console.WriteLine("Сериализовано: " + json);

//        var newLamp = JsonConvert.DeserializeObject<SmartLight2>(json);
//        Console.WriteLine($"Восстановлено: IsOn={newLamp.IsOn}, Brightness={newLamp.Brightness}");
//    }
//}


