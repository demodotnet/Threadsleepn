using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threadsleepn
{
    class myclass
    {
        public void mymethod()
        {
            for (int i = 0; i <=10; i++)
            {
                //Console.WriteLine(i);
                Console.WriteLine(Thread.CurrentThread.Name + "=" + i);
                Console.WriteLine(Thread.CurrentThread.Name+"Is going to sleep for 1 second");
                Thread.Sleep(new TimeSpan(0, 0, 20));
                //System.Threading.Thread.Sleep(1000); // 1 saniye bekler//

            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            ThreadStart tstart = new ThreadStart(obj.mymethod);
            Thread thr1 = new Thread(tstart);
            thr1.Name = "My Name";
            thr1.Start();
            Thread thr2 = new Thread(tstart);
            thr2.Name = "Your Name";
            thr2.Start();


            /*
             * Thread.Sleep(millisecondsTimeout)
             * ---------------------------
             * Thread .Sleep(1000); // 1 saniye bekler
             * ---------------------------
             * Thread.Sleep(TimeSpan.FromSeconds(1)); // 1 saniye bekler
             * ---------------------------
             * Thread.Sleep(TimeSpan.FromMinutes(1)); // 1 dakika bekler
             * ---------------------------
             * Thread.Sleep(TimeSpan.FromHours(1)); // 1 saat bekler
             * ---------------------------
             * Thread.Sleep(TimeSpan.FromDays(1)); // 1 gün bekler
             * 
             * Thread,Sleep method is used to pause the execution of the current thread for a specified amount of time.
             * It takes an integer parameter that represents the number of milliseconds to sleep.
             * For example, Thread.Sleep(1000) will pause the thread for 1 second.
             * You can also use TimeSpan to specify the duration in a more readable way, such as TimeSpan.FromSeconds(1) for 1 second.
             * This method is useful for simulating delays, waiting for resources, or controlling the timing of operations in a multi-threaded environment.
             * Thread.Sleep method is a static method of the Thread class in the System.Threading namespace.
             * Thread.Sleep method is a blocking call, meaning that it will block the current thread until the specified time has elapsed.
             * It is important to note that using Thread.Sleep can lead to performance issues if not used carefully, as it can cause unnecessary delays and reduce the responsiveness of an application.
             * Thread:
Thread 
Sleep():
Sleep is a static member method of thread class.
we have two sleep overloaded methods.
1)Thread.Sleep(int milliseconds);
This method will send a thread for sleep according to given milliseconds.


2)method
This method will take input as a timespan object

Thread.Sleep(TimeSpan obj);
We can consume in 5 ways,
1)Thread.Sleep(new TimeSpan());
2)Thread.Sleep(new TimeSpan(10));
3)Thread.Sleep(new TimeSPan(1,10,20));
4)Thread.Sleep(new Timespan(1,2,20,10));
5)Thread.Sleep(new TimeSpan(10,3,10,20,30));


            Thread.Sleep(new TimeSpan(0,0,1)); // 1 saniye bekler
                Thread.Sleep(new TimeSpan(0,0,0,1)); // 1 saniye bekler
                Thread.Sleep(new TimeSpan(0,0,0,0,1000)); // 1 saniye bekler
                Thread.Sleep(new TimeSpan(0,0,1,0)); // 1 dakika bekler
                Thread.Sleep(new TimeSpan(0,1,0,0)); // 1 saat bekler





             * 
             * 
             */

        }
    }
}
