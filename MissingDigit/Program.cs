// See https://aka.ms/new-console-template for more information

//int A;

//int TotalAmountC, UserInputB, UserInputA; 

//int UserInputA = 3;
//int UserInputB = 12;
//int TotalAmountC = 42;

//string x;

using System.Runtime.ConstrainedExecution;

int UserInputA, UserInputB, TotalAmountC;

string SolveForXMethod(string str) 
{
    str = Convert.ToString((TotalAmountC - UserInputB) / UserInputA);

    string x = str;

    return x;
}


Console.WriteLine("Press enter each parameter to find X: Ax + B =  C ");

Console.WriteLine($"Please enter Parameter A:");

// Read the user input and store it in a variable
UserInputA = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"Please enter Parameter B:");

// Read the user input and store it in a variable
UserInputB = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"Please enter Parameter C:");

// Read the user input and store it in a variable
TotalAmountC = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"X is equal to: {SolveForXMethod(str: string.Empty)}");

//static int[] TwoSum(int[] nums, int target)
//{
//    Map<Integer, Integer> map = new HashMap<>();
//    for (int i = 0; i < nums.Length; i++)
//    {
//        int cur = nums[i];
//        //
//        //
//        int x = target - cur;


//    }

//    if (map.containsKey(x))
//    {
//        return new int[] { map.get(x), i };
//    }
//    map.put(cur, i);
//    return null;
//}
