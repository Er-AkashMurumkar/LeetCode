
using System;

public class Solution
{
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        int[] count = new int[26];

        for (int i = 0; i < s.Length; i++)
        {
            count[s[i] - 'a']++;
            count[t[i] - 'a']--;
        }

        foreach (int c in count)
        {
            if (c != 0)
                return false;
        }

        return true;
    }
}

public class Program
{
    public static void Main()
    {
        Solution solution = new Solution();

        // Test Case 1
        Console.WriteLine(solution.IsAnagram("anagram", "nagaram"));
        // Expected: True

        // Test Case 2
        Console.WriteLine(solution.IsAnagram("rat", "car"));
        // Expected: False

        // Test Case 3
        Console.WriteLine(solution.IsAnagram("listen", "silent"));
        // Expected: True

        // Test Case 4
        Console.WriteLine(solution.IsAnagram("hello", "world"));
        // Expected: False

        // Test Case 5
        Console.WriteLine(solution.IsAnagram("", ""));
        // Expected: True
    }
}
