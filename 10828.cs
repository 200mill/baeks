using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Intrinsics;

namespace Application;

class App
{
    public static void Main()
    {
        var MyStack = new Stack<int>();
        int t = int.Parse(Console.ReadLine());
        for(int i = 0; i < t; i++)
        {
            string[] v = Console.ReadLine().Split(' ');
            string command = v[0];

            if (command == "push")
            {
                MyStack.Push(int.Parse(v[1]));
            }
            else if (command == "pop")
            {
                if (MyStack.Count == 0)
                {
                    Console.WriteLine("-1");
                    continue;
                }
                Console.WriteLine(MyStack.Pop());
            }
            else if (command == "size")
            {
                Console.WriteLine(MyStack.Count);
            }
            else if (command == "empty")
            {
                if(MyStack.Count == 0)
                    Console.WriteLine("1");
                else
                    Console.WriteLine("0");
            }
            else if (command == "top")
            {
                if(MyStack.Count == 0)
                {
                    Console.WriteLine("-1");
                    continue;
                }
                Console.WriteLine(MyStack.Peek());
            }
        }
    }
}