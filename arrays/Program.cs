using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;

namespace arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {

           // CollectionBase has three types

            //indexer based collection:
            //array
            //arraylist

             //   key/Value based collection:
             //hash list
             //sorted list
             //dictionary

            //priority based collection:
            // stack   :last value becomes the first and first becomes last
            //queue

            //stack
            //synatax:   
            //Stack stack=new stack();
            //initialisation:
            // Stack.Push(value);  or   stack.Pop(value);
            //    push is to add value    and      Pop is to display

            //syntax of array
            //datatypes identifier[]=new datatype[count];

            //initialization:
            //identifier [index]= value;

            int[] marks = new int[5];

            marks[0] = 80;
            marks[1] = 80;
            marks[2] = 80;
            marks[3] = 80;
            marks[4] = 80;

            foreach (int mark in marks)
            {

                Console.WriteLine("marks is" +" " + mark);
            }
            Console.ReadLine();

            //for each ---syntax

            // foreach (datatype identifier in collection)
            //{
            //       logic
            //}

            //syntax of object creation

            // className ObjectName = new className();

            //--------arraylist syntax

            //arraylist identifiear= new Arraylist();

            //initialisation:
            //    identifier.add = Value;

            int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };

            foreach(int number in numbers)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("----");

            ArrayList arrayList = new ArrayList();
            arrayList.Add("BTree");
            arrayList.Add(123);
            arrayList.Add('A');

            for (int i = 0; i < arrayList.Count; i++)
            {
                Console.WriteLine(arrayList[i]);
            }

            Console.WriteLine("-------------------------");
            //----List syntax
            //List <datatype>identifer=new List <datatype>();

            // Identifier.add();

            List<int> emplo = new List<int>();
            emplo.Add(111);
            emplo.Add(112);
            emplo.Add(113);
            emplo.Add(114);

            foreach(int empl in emplo)
            {
                Console.WriteLine(empl);
            }
            Console.ReadLine();


            Console.WriteLine("-----------------");

            //hashtable
            //it will not show in order it will rearrange

            Hashtable hashtable = new Hashtable();
            hashtable.Add("111", "saravana");
            hashtable.Add("112", "bharani");
            hashtable.Add("113", "dhanush");

            foreach(var item in hashtable.Keys)
            {
                Console.WriteLine(hashtable[item]);
            }
            Console.ReadLine();

            Console.WriteLine("-----------------");

            //sortedList

            // it will show in given order

            SortedList sortedList = new SortedList();
            sortedList.Add(1, 'e');
            sortedList.Add(2, 'd');
            sortedList.Add(3, 'f');

            foreach(var sort in sortedList.Keys)
            {
                Console.WriteLine(sortedList[sort]);
            }
            Console.ReadLine();
            Console.WriteLine("-----------------");

            //dictionary <TKey,TValue>

            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            dictionary.Add(111, "hii");
            dictionary.Add(112, "hello");
            dictionary.Add(113, "good");

            foreach(var values in dictionary)
            {
                Console.WriteLine(values);
            }
            Console.ReadLine();
            Console.WriteLine("-----------------");

            //stack is also called LIFO(last in first out)

            // first value becomes tast and the last value becoms first
            Stack stack = new Stack();
            stack.Push(100);
            stack.Push(101);
            stack.Push(102);

            while (stack.Count > 0)
            {
                Console.WriteLine(stack.Pop());
            }
            Console.ReadLine();
            Console.WriteLine("-----------------");

            //queue ---Enqueue,Dequeue 
            //it is also called FIFO

            Queue queue = new Queue();
            queue.Enqueue("name");
            queue.Enqueue("age");
            queue.Enqueue("city");

            while (queue.Count > 0)
            {
                Console.WriteLine(queue.Dequeue());
            }
            Console.ReadLine();

            Console.WriteLine("-----------------");

            //generic collection

            //stack<T> =New stack<T>():

            Stack<int> stack1 = new Stack<int>();
            stack1.Push(100);
            stack1.Push(101);
            stack1.Push(102);

            while (stack1.Count > 0)
            {

                Console.WriteLine(stack1.Pop());
            }
            Console.ReadLine();

            Console.WriteLine("-----------------");

            //queue <t>
            Queue<string> queue1 = new Queue<string>();
            queue1.Enqueue("hello");
            queue1.Enqueue("Helllo");

            //while (queue1.Count < 0)
            //{
            //    Console.WriteLine(queue1.Dequeue());
            //}
            //Console.ReadLine();

            foreach(string que in queue1)
            {
                Console.WriteLine(que);
            }
        }
    }
}
