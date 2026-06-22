using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crowler
{

    [MemoryDiagnoser]
    public class CrawlerBenchmark
    {
        private static string[] SamplesPath = new[]
        {
            "C:\\Users\\abdel\\source\\repos\\Crowler\\Crowler\\Samples\\s1.txt",
            "C:\\Users\\abdel\\source\\repos\\Crowler\\Crowler\\Samples\\s2.txt"

        };

        [Benchmark]
        public void Sequential()
        {
            //Sequential
            ////read file as a string
            string text = ReadTextForSequential(SamplesPath);
            ////split string by " "
            string[] words = Split(text);
            ////store words in a datastructure 
            ConcurrentDictionary<string, int> keyValuePairs = GetWordsFrequency(words);
            //print each name with frequency
            //PrintWordsFrequency(keyValuePairs);
            

            //var finalDict = new ConcurrentDictionary<string, int>();

            //foreach (var path in SamplesPath)
            //{
            //    var dict = ProcessFile(path);

            //    foreach (var kvp in dict)
            //    {
            //        finalDict.AddOrUpdate(
            //            kvp.Key,
            //            kvp.Value,
            //            (key, oldValue) => oldValue + kvp.Value
            //        );
            //    }
            //}

        }

        [Benchmark]
        public void ParallelForEach()
        {
            ConcurrentDictionary<string, int> keyValuePairs = new ConcurrentDictionary<string, int>();

            Parallel.ForEach(SamplesPath, path =>
            {

                var dicts = ProcessFile(path);

                foreach (var kvp in dicts)
                {
                    keyValuePairs.AddOrUpdate(kvp.Key, kvp.Value, (key, oldValue) => oldValue + kvp.Value);
                }
            });

            //PrintWordsFrequency(keyValuePairs);
        }

        [Benchmark]
        public async Task  TaskWhenAll()
        {
            ConcurrentDictionary<string, int> keyValuePairs = new ConcurrentDictionary<string, int>();


            var tasks = new List<Task<ConcurrentDictionary<string, int>>>();

            foreach (string s in SamplesPath)
            {
                tasks.Add(Task.Run(() => ProcessFile(s)));
            }

            var result = await Task.WhenAll(tasks);

            foreach (var dict in result)
            {
                foreach (var kvp in dict)
                {
                    keyValuePairs.AddOrUpdate(kvp.Key, kvp.Value, (key, oldValue) => oldValue + kvp.Value);
                }
            }

            //PrintWordsFrequency(keyValuePairs);
        }

        [Benchmark]
        public void ParallelLocalMerge()
        {
            var BagsOfDicts = new ConcurrentBag<ConcurrentDictionary<string, int>>();

            var keyValuePairs = new ConcurrentDictionary<string, int>();

            Parallel.ForEach(SamplesPath, path =>
            {

                BagsOfDicts.Add(ProcessFile(path));

            });

            foreach (ConcurrentDictionary<string, int> dict in BagsOfDicts)
            {
                foreach (var kvp in dict)
                {
                    keyValuePairs.AddOrUpdate(kvp.Key, kvp.Value, (key, oldValue) => oldValue + kvp.Value);
                }
            }

            //print each name with frequency
            //PrintWordsFrequency(keyValuePairs);
        }

        private static ConcurrentDictionary<string, int> ProcessFile(string path)
        {
            string text = ReadText(path);
            string[] words = Split(text);
            ConcurrentDictionary<string, int> keyValuePairs = GetWordsFrequency(words);
            return keyValuePairs;
        }


        private static string ReadText(string path)
        {
            string result = "";
            string text = File.ReadAllText(path);
            result = result + " " + text;

            return result;
        }


        private static string ReadTextForSequential(string[] samplesPath)
        {
            string result = "";
            foreach (var path in samplesPath)
            {
                string text = File.ReadAllText(path);
                result = result + " " + text;
            }
 
            return result;
        }

        private static string[] Split(string text)
        {
            List<string> list = new List<string>(); //"ahmed, "
            string word = ""; // "younis" 
            foreach (var ch in text)
            {
                if (ch == '\r')
                    continue;

                if ((ch == ' ' || ch == '\n') && word.Length != 0)
                {
                    list.Add(word);
                    word = "";
                }
                else
                {
                    word += ch;
                }
            }
            if (word != "")
                list.Add(word);

            string[] arr = new string[list.Count];
            int i = 0;
            foreach (var item in list)
            {
                arr[i++] = item;
            }

            return arr;
        }

        private static ConcurrentDictionary<string, int> GetWordsFrequency(string[] words)
        {
            ConcurrentDictionary<string, int> dict = new ConcurrentDictionary<string, int>();
            foreach (var word in words)
            {

                dict.AddOrUpdate(word, 1, (key, oldValue) => oldValue + 1);

                //if (dict.ContainsKey(word))
                //{
                //    dict[word]++;
                //}
                //else
                //{
                //    dict[word] = 1;
                //}
            }

            return dict;
        }

        private static void PrintWordsFrequency(ConcurrentDictionary<string, int> dict)
        {
            foreach (var kvp in dict)
            {
                Console.WriteLine($"{kvp.Key} : {kvp.Value}");
            }
        }
    }
}
