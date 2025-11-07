public delegate void TempratureEventHandler(string message);
public delegate void MotionEventHandler(string message);
internal class SmartHome
{
    public class TemperatureSensor
    {
        public event TempratureEventHandler OnOverheat;
        public void CheckTemperature(int currentTemp)
        {
            if (currentTemp > 30)
            {
                OnOverheat?.Invoke($"!! Темпиратура критическая: {currentTemp}^C!");
            }
        }
    }
}
public class MotionSensor
{
    public event MotionEventHandler OnMotionDetected;
    public void DetectMotion(bool isMotion)
    {
        if (isMotion)
        {
            OnMotionDetected?.Invoke("!! Обнаружено движение в коридору!");
        }
    }
}
public class Notifier
{
    public static void SendTemperatureAlert(string message)
    {
        Console.WriteLine($"[Уведомление] {message}");
    }
    public static void LogMotionEvent(string message)
    {
        Console.WriteLine($"[Лог] {message} (время: {DateTime.Now})");
    }
}
public class SmartLight
{
    private bool On = false;
    public void GOn(string message)
    {
        if (!On)
        {
            On = true;
            Console.WriteLine("[Лампочка]! Выключена (прошло время без движения)");
        }
    }
    public void GOff()
    {
        if (!On)
        {
            On = false;
            Console.WriteLine("[Лампочка]! Выключена (прошло время без движения)");
        }
    }
}

