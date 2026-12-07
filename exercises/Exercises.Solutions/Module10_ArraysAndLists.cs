namespace CSharpFundamentals.Exercises;

public static class Module10_ArraysAndLists
{
    public static int FindMax(int[] numbers)
    {
        int max = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
                max = numbers[i];
        }
        return max;
    }

    public static int[] ReverseCopy(int[] numbers)
    {
        int[] copy = new int[numbers.Length];
        numbers.CopyTo(copy, 0);
        Array.Reverse(copy);
        return copy;
    }

    public static List<int> RemoveDuplicates(List<int> ids)
    {
        List<int> result = new List<int>();
        foreach (int id in ids)
        {
            if (!result.Contains(id))
                result.Add(id);
        }
        return result;
    }

    public static double Average(List<int> values)
    {
        if (values.Count == 0)
            return 0;

        int sum = 0;
        foreach (int value in values)
        {
            sum += value;
        }
        return (double)sum / values.Count;
    }
}
