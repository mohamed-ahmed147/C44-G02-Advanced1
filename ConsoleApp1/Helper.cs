using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Helper
    {
        public static void ReverseArrayList(ArrayList arrayList)
        {
            for (int i = 0; i < arrayList.Count; i++)
            {
                for (int j = i + 1; j < arrayList.Count; j++)
                {
                    object temp = arrayList[i];
                    arrayList[i] = arrayList[j];
                    arrayList[j] = temp;
                }
            }
        }

        public static List<int> ReturnEvenOnly(List<int> list)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] % 2 == 0)
                    result.Add(list[i]);
            }

            return result;
        }


        public static int FindFirstNonRepeated(string input)
        {
            Dictionary<char, int> result = new Dictionary<char, int>();
            int count = 0;
            foreach (char c in input)
            {
                if (result.ContainsKey(c)) // c=>2
                    result[c] = count++;
                else
                    result[c] = 1; 
            }

            for (int i = 0; i < input.Length; i++)
            {
                if (result[input[i]] == 1)
                    return i;
            }

            return -1;
        }
    }
}
