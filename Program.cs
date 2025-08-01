using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Async_Await_Methods
{
    internal class Program
    {//what is task
        //A task represents an asynchronous operation. It can be used to run code in the background without blocking the main thread.
        //What is async and await
        //Async and await are keywords in C# that allow you to write asynchronous code more easily.
        //The async keyword is used to declare a method as asynchronous, meaning it can run in the background without blocking the main thread.
        //The await keyword is used to pause the execution of an asynchronous method until the awaited task is complete, allowing other code to run in the meantime.
        //What is Task.Delay
        //Task.Delay is a method that creates a task that completes after a specified time delay. It is often used to simulate asynchronous operations or to introduce a delay in the execution of code.
        static async Task  Main(string[] args)//asnc makes the method asynchronous
        {
            Console.WriteLine("Async and Await Methods Example");
            Console.WriteLine("Fetch student data.....!!!");

            string result = await FetchStudentDataAsync();//await is used to wait for the completion of the asynchronous method//await tells the compiler to pause the execution of the method until the awaited task is complete
            Console.WriteLine(result);
            Console.WriteLine("Data fetching completed.");
        }
        static async Task<string> FetchStudentDataAsync()
        {
            // Simulating a delay to mimic an asynchronous operation
            await Task.Delay(2000);
            return "Student data fetched successfully!";
        }
    }
}
