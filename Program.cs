using System.Globalization;

namespace ChallengeLabs_11._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 0,0,1,2,2,1};
            Sort(nums);
            foreach (var item in nums)
            {
                Console.WriteLine(item);
            }
        }
        static void Sort(int[] nums )
        {
            int count0 = 0;
            int count1 = 0;
            int count2 = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] == 0)
                {
                    count0++;
                }
                else if (nums[i] == 1)
                {
                    count1++;
                }
                else
                {
                    count2++;
                }
            }
            for (int i = 0; i < nums.Length; i++)
            {
                if (i < count0)
                {
                    nums[i] = 0;
                }
                else if (i < count0 + count1)
                {
                    nums[i] = 1;
                }
                else
                {
                    nums[i] = 2;
                }
            }


        }
    }
}
