using HtmlAgilityPack;
using Newtonsoft.Json;
//public class Fruit
//{
//    public string? Name { get; set; }
//    public int Quantity { get; set; }
//    static void Main()
//    {
//        Fruit apple = new() { Name = "Яблоко", Quantity = 5 };
//        string json = JsonConvert.SerializeObject(apple);
//        Console.WriteLine("В JSON" + json);

//        var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
//        Console.WriteLine($"Объект: {deserialized?.Name} " +
//            $"- {deserialized?.Quantity} шт.");
//    }

//}

//static async Task Main()
//{
//    Console.Write("Введите URL сайта: ");
//    string? url = Console.ReadLine();
//    if (!string.IsNullOrWhiteSpace(url))
//    {
//        try
//        {
//            HttpClient client = new HttpClient();
//            string html = await client.GetStringAsync(url);
//            HtmlDocument doc = new HtmlDocument();
//            doc.LoadHtml(html);
//            var titleNode = doc.DocumentNode.SelectSingleNode("//title");
//            if (titleNode != null)
//            {
//                Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
//            }
//            else
//            {
//                Console.WriteLine("Заголовок страницы не найден");
//            }
//        }
//        catch(Exception ex)
//        {
//            Console.WriteLine("Ошибка: " + ex.Message);
//        }
//    }
//    else
//    {
//        Console.WriteLine("URL не может быть пустым.");
//    }
//}

//string nonNullableName = "Ария";
//string? nellableName = null;
//Console.WriteLine(nellableName?.Length);
//string? name2 = null;
//string result = name2 ?? "Default";
//Console.WriteLine(result);
//int? num = null;
//Console.WriteLine(num);
//num = 10;
//Console.WriteLine(num);
using static SmartHome;

namespace Program
{
    internal class Program
    {
        //public delegate void MessageHandler(string text);
        //public delegate void NumberHandler(int number);
        //static void Main(string[] args)
        //{
        //    MessageHandler handler = ShowMessage;
        //    handler("Привет Мир!");
        //}
        //static void ShowMessage(string message)
        //{
        //    Console.WriteLine($"Сообщение: {message}");
        //}
        //static void Double(int num) => Console.WriteLine($"Удвоено: {num * 2}");
        //static void Square(int num) => Console.WriteLine($"Квадрат: {num * num}");

        //static void Main(string[] args)
        //{
        //    //    NumberHandler handler = Double;
        //    //    handler += Square;
        //    //    handler(5);
        //}
        //static void Main(string[] args)
        //{
        //    Player player = new Player();
        //    player.OnDeath += () => Console.WriteLine("Враги празднуют победу!");
        //    player.OnDeath += ShowGameOver;
        //    player.TakeDamage(100);
        //}
        //static void ShowGameOver() => Console.WriteLine("GAME OVER");
        //static void Main(string[] args)
        //{
            
        //    var tempSensor = new TemperatureSensor();
        //    var motionSensor = new MotionSensor();
        //    var smartLight = new SmartLight();

        //    tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
        //    motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
        //    motionSensor.OnMotionDetected += smartLight.GOn;

        //    Console.WriteLine("=== Симуляция умного дома ===");

            
        //    motionSensor.DetectMotion(true);
        //    smartLight.GOn("Обнаружение движение");
        //    Thread.Sleep(3000);
        //    smartLight.GOff();
        //}
    }

}


