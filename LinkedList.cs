using System;
using System.Collections.Generic;
using System.Text;

namespace Week12_12._1
{
    // goal:  Given the head of a singly linked list, return true if it is a palindrome or false otherwise. 
    public class LinkedList
    {
        public class Node
        {
            public int Data { get; set; }
            public Node next;

            public Node(int data)
            {
                Data = data;
                next = null;
            }
        }


        public class myLinkedList()
        {

            public Node Head { get; set; }
            public void Add(int data)
            {
                Node newNode = new Node(data);
                if (Head == null)
                {
                    Head = newNode;
                    return;
                }
                Node current = Head;
                while (current.next != null)
                {
                    current = current.next;
                }
                current.next = newNode;
            }
        }
        public static bool IsPalindrome(Node head)
        {
            if (head == null || head.next == null)
            {
                return true;
            }

            Stack<int> stack = new Stack<int>();
            Node current = head;

            while (current != null)
            {
                stack.Push(current.Data);
                current = current.next;
            }

            current = head;
            while (current != null)
            {
                if (current.Data != stack.Pop())
                {
                    return false;
                }
                current = current.next;
            }
            return true;
        }
    }
}
