using System;
using System.Threading;

public delegate void TimerDelegate();

public class Timer
{
    private int _seconds;
    private TimerDelegate _method;
    private Thread _thread;
    private bool _isRunning;

    public Timer(int seconds, TimerDelegate method)
    {
        _seconds = seconds;
        _method = method;
    }

    public void Start()
    {
        _isRunning = true;
        _thread = new Thread(Run);
        _thread.Start();
    }

    private void Run()
    {
        while (_isRunning)
        {
            Thread.Sleep(_seconds * 1000);
            _method();
        }
    }

    public void Stop()
    {
        _isRunning = false;
    }
}

class Program
{
    static void ShowMessage1()
    {
        Console.WriteLine("Таймер 1: " + DateTime.Now);
    }

    static void ShowMessage2()
    {
        Console.WriteLine("Таймер 2: " + DateTime.Now);
    }

    static void Main()
    {
        Timer timer1 = new Timer(2, ShowMessage1);
        Timer timer2 = new Timer(3, ShowMessage2);

        timer1.Start();
        timer2.Start();

        Console.ReadLine();
    }
}