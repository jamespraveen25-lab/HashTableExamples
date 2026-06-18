using System;
using System.Collections;
using System.Collections.Generic;

namespace CollectionsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ArrayList students = new ArrayList();
            students.Add("james");
            students.Add("romanreings");
            students.Add("gopi");
            Console.WriteLine(" ArrayList ");
            Console.WriteLine("Student Names:");
            foreach (string student in students)
            {
                Console.WriteLine(student);
            }
            Hashtable ht = new Hashtable();
            ht.Add(111, "james");
            ht.Add(122, "romanreings");
            ht.Add(133, "gopi");
            Console.WriteLine(" Hashtable");
            Console.WriteLine("Student Roll Numbers and Names:");
            foreach (DictionaryEntry item in ht)
            {
                Console.WriteLine("Roll No: " + item.Key + "  Name: " + item.Value);
            }
            Queue queue = new Queue();
            queue.Enqueue("romanreings");
            queue.Enqueue("gopi");
            queue.Enqueue("james");

            Console.WriteLine("Queue");
            Console.WriteLine("Dequeued Student: " + queue.Dequeue());

            Console.WriteLine("Remaining Students in Queue:");
            foreach (string student in queue)
            {
                Console.WriteLine(student);
            }
            Stack stack = new Stack();
            stack.Push("uff");
            stack.Push(" WWE");
            stack.Push("fifa");

            Console.WriteLine("Stack");
            Console.WriteLine("Popped Service: " + stack.Pop());

            Console.WriteLine("Remaining Services in Stack:");
            foreach (string service in stack)
            {
                Console.WriteLine(service);
            }
        }
    }
}