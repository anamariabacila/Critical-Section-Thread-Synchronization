using System;
using lab4_SO;

class Program
{
    static int globalCounter = 0;//variabila de counter comuna pentru ambele thread-uri
    static volatile bool running = true;//variabila pentru a controla rularea thread-urilor

    static WinApiClass.CRITICAL_SECTION criticalSection;

    static void Main(string[] args)
    {
        WinApiClass.InitializeCriticalSection(out criticalSection);//initializarea secțiunii critice

        uint id1, id2;//variabile pentru a stoca ID-urile thread-urilor
        WinApiClass.LPTHREAD_START_ROUTINE workerProc = new WinApiClass.LPTHREAD_START_ROUTINE(Worker);//delegatul care va reprezenta funcția de lucru a thread-urilor

        uint h1 = WinApiClass.CreateThread(//crearea primului thread
            IntPtr.Zero,
            0,
            workerProc,
            IntPtr.Zero,
            0,
            out id1
        );

        uint h2 = WinApiClass.CreateThread(//crearea celui de-al doilea thread
            IntPtr.Zero,
            0,
            workerProc,
            IntPtr.Zero,
            0,
            out id2
        );

        Console.WriteLine("Press Enter to stop");//mesaj pentru utilizator
        Console.ReadLine();//asteptarea inputului utilizatorului pentru a opri thread-urile

        running = false;//setarea variabilei de control pentru a opri thread-urile

        WinApiClass.WaitForSingleObject((IntPtr)h1, WinApiClass.INFINITE);//asteptarea terminării primului thread
        WinApiClass.WaitForSingleObject((IntPtr)h2, WinApiClass.INFINITE);//asteptarea terminării celui de-al doilea thread

        WinApiClass.CloseHandle(h1);//închiderea handle-ului primului thread
        WinApiClass.CloseHandle(h2);//închiderea handle-ului celui de-al doilea thread

        WinApiClass.DeleteCriticalSection(ref criticalSection);//ștergerea secțiunii critice
    }

    static uint Worker(IntPtr lpParameter)//funcția de lucru a thread-urilor
    {
        while (running)//rularea continuă a thread-urilor atâta timp cât variabila de control este true
        {
            WinApiClass.EnterCriticalSection(ref criticalSection);//intrarea în secțiunea critică pentru a proteja accesul la variabila globalCounter
            try
            {
                for (int i = 0; i < 10; i++)//incrementarea variabilei globalCounter de 10 ori
                {
                    globalCounter++;//incrementarea variabilei globale
                    Console.WriteLine($"Thread ID = {Environment.CurrentManagedThreadId}, Counter = {globalCounter}");
                }
            }
            finally
            {
                WinApiClass.LeaveCriticalSection(ref criticalSection);//ieșirea din secțiunea critică pentru a permite altor thread-uri să acceseze variabila globalCounter
            }

            Delay(300);
        }

        return 0;
    }

    static void Delay(int ms)
    {
        int start = Environment.TickCount;
        while (Environment.TickCount - start < ms)
        {
        }
    }
}