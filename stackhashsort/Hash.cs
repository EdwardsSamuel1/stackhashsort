using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stackhashsort
{
    public class Hash
    {
        public class Table
        {
            public string[] hashArray;
            static int Length;

            public Table(int length)
            {
                hashArray = new string[length];
                Length = length;
            }
            public int Hash(string input)
            {
                int total = 0;
                foreach (char c in input)
                {
                    total += (c - '0');
                }

                return total % Length;
            }
            public void Insert(string input)
            {
                int hashValue = Hash(input);
                hashArray[hashValue] = input;
            }

            public int Search(string input)
            {
                if (hashArray[Hash(input)] == input)
                {
                    return Hash(input);
                }
                else
                    return -1;
            }
        }

    }
}
