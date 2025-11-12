using System;
using System.Collections.Generic;
using System.Text;


namespace Crowler
{
    public static class StringExtensions
    {
        public static string[] SplitString(this string input, char[] delimiters)
        {
            if (string.IsNullOrEmpty(input))
                return Array.Empty<string>();

            List<string> result = new List<string>();
            StringBuilder word = new StringBuilder();

            foreach (char ch in input)
            {
                bool isDelimiter = false;

                foreach (char delimiter in delimiters)
                {
                    if (ch == delimiter)
                    {
                        isDelimiter = true;
                        break;
                    }
                }

                if (isDelimiter)
                {
                    if (word.Length > 0)
                    {
                        result.Add(word.ToString());
                        word.Clear();
                    }
                }
                else
                {
                    word.Append(ch);
                }
            }

            if (word.Length > 0)
            {
                result.Add(word.ToString());
            }

            return result.ToArray();
        }

        public static string JoinWith(this string[] array, string separator)
        {
            if (array == null || array.Length == 0)
                return string.Empty;

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < array.Length; i++)
            {
                result.Append(array[i]);
                if (i < array.Length - 1)
                {
                    result.Append(separator);
                }
            }

            return result.ToString();
        }

        public static int CountChar(this string input, char character)
        {
            if (string.IsNullOrEmpty(input))
                return 0;

            int count = 0;
            foreach (char ch in input)
            {
                if (ch == character)
                    count++;
            }

            return count;
        }

    }

}