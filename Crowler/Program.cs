using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
// using Crowler.Helpers;

namespace Crowler
{
    internal class Program
    {
        private static string[] SamplesPath = new[]
        {
            "D:\\SelfDevDemos\\Crowler\\Crowler\\Samples\\s1.txt",
            "D:\\SelfDevDemos\\Crowler\\Crowler\\Samples\\s2.txt"
        };

        static async Task Main(string[] args)
        {
            string text = await ReadTextAsync();


            char[] delimiters = { ' ', '\n', '\r', '\t' };
            string[] words = text.SplitString(delimiters);


            Dictionary<string, int> keyValuePairs = GetWordsFrequencyParallel(words);


            PrintWordsFrequency(keyValuePairs);

            Console.WriteLine($"\nTotal words: {words.Length}");
            Console.WriteLine($"CPU cores used: {Environment.ProcessorCount}");
        }


        private static async Task<string> ReadTextAsync()
        {
            /* StringBuilder result = new StringBuilder();

             foreach (var path in SamplesPath)
             {
                 string text = await File.ReadAllTextAsync(path);
                 result.Append(" ");
                 result.Append(text);
             }
             return result.ToString();
            */
            return await File.ReadAllTextAsync(SamplesPath[0]);
        }


        private static Dictionary<string, int> GetWordsFrequencyParallel(string[] words)
        {
            var dict = new Dictionary<string, int>();
            object lockObj = new object();

            Parallel.ForEach(words, word =>
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    lock (lockObj)
                    {
                        if (dict.ContainsKey(word))
                        {
                            dict[word]++;
                        }
                        else
                        {
                            dict[word] = 1;
                        }
                    }
                }
            });

            return dict;
        }

        private static void PrintWordsFrequency(Dictionary<string, int> dict)
        {
            foreach (var kvp in dict)
            {
                Console.WriteLine($"{kvp.Key} : {kvp.Value}");
            }
        }
    }
}