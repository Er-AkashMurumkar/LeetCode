
using System;
using System.Collections.Generic;

public class Program
{
    public static IList<IList<string>> GroupAnagrams(string[] strs)
    {
        var map = new Dictionary<string, List<string>>();

        foreach (string w in strs)
        {
            int[] count = new int[26];

            foreach (char c in w)
                count[c - 'a']++;

            string key = string.Join('#', count);

            if (!map.TryGetValue(key, out var list))
            {
                list = new List<string>();
                map[key] = list;
            }

            list.Add(w);
        }

        return new List<IList<string>>(map.Values);
    }

    public static void Main()
    {
        // Test Case 1
        string[] input1 = { "eat", "tea", "tan", "ate", "nat", "bat" };

        // Test Case 2
        string[] input2 = { "" };

        // Test Case 3
        string[] input3 = { "a" };

        // Test Case 4
        string[] input4 = { "abc", "bca", "cab", "xyz" };

        Test(input1, "Test Case 1");
        Test(input2, "Test Case 2");
        Test(input3, "Test Case 3");
        Test(input4, "Test Case 4");
    }

    public static void Test(string[] input, string testName)
    {
        var result = GroupAnagrams(input);

        Console.WriteLine(testName);
        Console.WriteLine("Input: [" + string.Join(", ", input) + "]");
        Console.WriteLine("Output:");

        foreach (var group in result)
        {
            Console.WriteLine("[" + string.Join(", ", group) + "]");
        }

        Console.WriteLine("--------------------------");
    }
}
