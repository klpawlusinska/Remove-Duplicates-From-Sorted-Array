using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_Duplicates_From_Sorted_Array
{
    public class Solution
    {   
        static void Main(string[] args)
        {
            int[] nums = { 1, 1, 1, 2, 2, 3, 3, 3, 3, 3, 17, 22, 22, 23, 55, 60, 77, 77, 77, 77 };

            Console.Write("Szereg liczb z duplikatami: ");
            foreach (int i in nums)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
            int k = RemoveDuplicates(nums);

            Console.Write("Szereg liczb bez duplikatów: ");
            for (int i = 0; i < k; i++)
            {
                Console.Write(nums[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Liczba unikalnych elementów: " + k);

        }
        static int RemoveDuplicates(int[] nums)
        {
            int k = 1;

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] != nums[i - 1])
                {
                    nums[k] = nums[i];
                    k++;
                }
            }
            return k;
        }
    }
}
