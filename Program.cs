namespace Week12_12._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ransom note program:");

            Console.WriteLine(IsRansom("a", "b"));
            Console.WriteLine(IsRansom("aa", "ab"));
            Console.WriteLine(IsRansom("aa", "aab"));

            Console.WriteLine("\nPalindrome Linked List:");
            LinkedList.myLinkedList list = new LinkedList.myLinkedList();
            list.Add(1);
            list.Add(2);
            list.Add(2);
            list.Add(1);
            Console.WriteLine(LinkedList.IsPalindrome(list.Head));

            LinkedList.myLinkedList list2 = new LinkedList.myLinkedList();
            list2.Add(1);
            list2.Add(2);
            Console.WriteLine(LinkedList.IsPalindrome(list2.Head));
        }

        public static bool IsRansom(string ransomNote, string magazine)
        {
            if(magazine.Length< ransomNote.Length)
            {
                return false;
            }
            Dictionary<char, int> ransomChar = new Dictionary<char, int>();
            foreach(char c in ransomNote)
            {
                if(ransomChar.ContainsKey(c))
                    {
                    ransomChar[c]++;
                    }
                else
                    ransomChar[c] = 1;
            }

            foreach(char c in magazine)
            {
                if (ransomChar.ContainsKey(c))
                {
                    ransomChar[c]--;
                    if(ransomChar[c] == 0)
                    {
                        ransomChar.Remove(c);
                    }
                }

            }
            if(ransomChar.Count == 0)
            {
                return true;
            }
            return false;
        }
    }
}
