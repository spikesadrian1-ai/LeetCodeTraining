using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TwoSum
{
    public class Solution
    {
        public int[] TwoSum(int[] nums, int target)
        {
            ////////////////////////////////////////////////////////////////

            /// TWP-POINTER SOLUTION

            int FirstNum = nums[0];
            int SecondNum = nums.Length - 1;
            int CorrectIndex = 0;
            int CorrectNumber = 0;

            //int[] NewNumArray;// = { FirstNum, SecondNum };

            while (FirstNum < SecondNum)
            {
                //  EQUATION
                int sum = nums[FirstNum] + nums[SecondNum - 1];
                
                //NewNumArray = [FirstNum, SecondNum];

                if (sum == target)
                {
                    int length = 0;
                    ///int length = nums[SecondNum];
                    ///FirstNum.GetType();
                    ///Index.Start.Value.Equals(nums[1].ToString());
                    ///SecondNum.CompareTo(sum);
                    ///foreach (var item in collection)
                    ///{
                    ///}
                    for (int i = 0; i < nums.Length; i++)
                    {

                        nums[length] = i;
                        //length++;

                        if ((sum - (FirstNum)) == nums[i])
                        {
                            //
                            CorrectNumber = sum - (FirstNum);
                            CorrectIndex = nums[SecondNum];
                        }
                        int index = Array.IndexOf(nums, $"{(sum - (FirstNum))}");
                        
                    }
                    ///var value;

                    if ((sum - (FirstNum)) == nums[SecondNum])
                    {
                        ///nums[SecondNum].CompareTo(sum - (FirstNum)); 
                        ///nums[SecondNum].ToString();
                        ///nums[SecondNum].GetType();
                        ///nums[SecondNum].GetTypeCode();
                        ///CorrectIndex++;

                        ///
                        CorrectNumber = nums[SecondNum];
                        
                    }

                    ///return CorrectNumber[SecondNum];
                    ///return [FirstNum, SecondNum + 1];
                    ///return NewNumArray;
                    ///string FirstDigit = FirstNum.ToString();
                    ///string SecondDigit = SecondNum.ToString();
                    ///int one = nums[0];
                    ///int two = SecondNum +  1; //nums[1];

                    return new int[]
                    {
                         nums[FirstNum]
                       , CorrectNumber
                       , CorrectIndex
                       , target
                    };

                    ///return new int[] 
                    ///{
                    ///   //  (int)(Convert.ToUInt32(FirstDigit))
                    ///   //, (int)(Convert.ToUInt32(SecondDigit))
                    ///   //, (int) Convert.ToUInt32( nums[0])
                    ///   //, nums[1]
                    ///     one
                    ///   , two
                    ///   , nums[FirstNum]
                    ///   , nums[SecondNum + 1]
                    ///   , CorrectIndex
                    ///   , CorrectNumber
                    ///   , target 
                    ///};
                    ///return new [] nums[FirstNum], nums[SecondNum + 1]
                    ///FirstDigit = Convert.ToString(FirstNum);
                    ///SecondDigit = Convert.ToString(SecondNum + 1);
                    ///return new int[] { nums[FirstNum], nums[SecondNum + 1] };
                    ///return new string[] { FirstDigit, SecondDigit + 1 };
                    ///return string FirstDigit, SecondDigit;
                    ///return NewArray(nums, target, FirstNum, SecondNum);
                   
                }
                else if (sum < target)
                {
                    FirstNum++;
                }
                else
                {
                    SecondNum--;
                }

            }

            ///return NewNumArray[FirstNum, SecondNum];
            ///return ArrayList[FirstNum, SecondNum].;
            ///return new Array[FirstNum, SecondNum];
            ///.GetValue(SecondNum, FirstNum);
            ///return nums[FirstNum, SecondNum];
            ///return TwoSum(nums, target);
            ///return nums[(FirstNum, SecondNum).First];
            ///return new int NewNumArray[SecondNum,FirstNum];
            ///return Convert.ToString(NewNumArray[FirstNum, SecondNum]);
            ///return new int[] { FirstNum, SecondNum, nums[0], nums[1], target };

            //return new int[]
            //{
            //      nums[FirstNum]
            //    , CorrectNumber
            //    , target
            //};

            //return new int[] { nums[FirstNum], nums[SecondNum + 1], target };
            return NewArray(nums, target, FirstNum, SecondNum);
            ///return new int[] {FirstNum, nums[1], target};

            ////////////////////////////////////////////////////////////////

            //int[] result = new int[2];

            //for (int i = 0; i < nums.Length; i++)
            //{
            //    //result[i] = nums[i];
            //    for (int j = 0; j < nums.Length; j++)
            //    {
            //        if (nums[i] + nums[j] == target)
            //        {
            //            result[0] = i;
            //            result[1] = j;

            //            return result;
            //        }
            //    }
            //}

            //return result;

            ///////////////////////////////////////////////////////////////
            ///

            /// HASHMAP SOLUTION

            //Create a Dictionary to store each number
            //Dictionary<int, int> Map = [];
            ////foreach (int x in nums) { }

            //for (int i = 0; i < nums.Length; i++)
            //{
            //    //result[nums[i]] = i;
            //    int result = target - nums[i];

            //    // 
            //    if (Map.ContainsKey(result))
            //    { 

            //    } 

            //    //else { Map[i] = result; }
            //}

            //return new int[0];


        }

        private static int[] NewArray(int[] nums, int target, int FirstNum, int SecondNum)
        {
            return new int[] { FirstNum, SecondNum, nums[0], nums[1], target };
        }
    }
}
