using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Pragmastat;
using System.Collections.Concurrent;
using System.Linq;

namespace Crowler

//suppose we have tons of files, so we need to crowling it with multithread, consider to use concurrent data structure 
//calculate benchmark for each method, and compare the result
//3days 
{
    internal class Program
    {
        private static string[] SamplesPath = new[]
        {
            "C:\\Users\\abdel\\source\\repos\\Crowler\\Crowler\\Samples\\s1.txt",
            "C:\\Users\\abdel\\source\\repos\\Crowler\\Crowler\\Samples\\s2.txt"

        };
        static async Task Main(string[] args)
        {
            //Sequential 
            //////read file as a string
            //string text = ReadText(SamplesPath);
            //////split string by " "
            //string[] words = Split(text);
            //////store words in a datastructure 
            //ConcurrentDictionary<string, int> keyValuePairs = GetWordsFrequency(words);
            //print each name with frequency
            //PrintWordsFrequency(keyValuePairs);


            //Parallel + concurrentDict

            //ConcurrentDictionary<string, int> keyValuePairs = new ConcurrentDictionary<string, int>();

            //Parallel.ForEach(SamplesPath, path =>
            //{

            //    var dicts = ProcessFile(path);

            //    foreach (var kvp in dicts)
            //    {
            //        keyValuePairs.AddOrUpdate(kvp.Key, kvp.Value, (key, oldValue) => oldValue + kvp.Value);
            //    }
            //});

            //PrintWordsFrequency(keyValuePairs);


            //Parallel + local Dicts + merge
            //var BagsOfDicts = new ConcurrentBag<ConcurrentDictionary<string, int>>();

            //var keyValuePairs = new ConcurrentDictionary<string, int>();

            //Parallel.ForEach(SamplesPath, path =>
            //{

            //    BagsOfDicts.Add(ProcessFile(path));  

            //});

            //foreach (ConcurrentDictionary<string, int> dict in BagsOfDicts)
            //{
            //    foreach(var kvp in dict)
            //    {
            //        keyValuePairs.AddOrUpdate(kvp.Key, kvp.Value, (key, oldValue) => oldValue + kvp.Value);
            //    }
            //}

            ////print each name with frequency
            //PrintWordsFrequency(keyValuePairs);


            //Task
            //ConcurrentDictionary<string, int> keyValuePairs = new ConcurrentDictionary<string, int>();


            //var tasks = new List<Task<ConcurrentDictionary<string, int>>>();

            //foreach (string s in SamplesPath)
            //{
            //    tasks.Add(Task.Run(() => ProcessFile(s)));
            //}

            //var result = await Task.WhenAll(tasks);

            //foreach (var dict in result) 
            //{
            //    foreach(var kvp in dict)
            //    {
            //        keyValuePairs.AddOrUpdate(kvp.Key, kvp.Value, (key, oldValue) => oldValue + kvp.Value);
            //    }
            //}

            //PrintWordsFrequency(keyValuePairs);

            BenchmarkRunner.Run<CrawlerBenchmark>();

        }

        private static ConcurrentDictionary<string,int> ProcessFile(string path)
        {
            string text = ReadText(path);
            string[] words = Split(text);
            ConcurrentDictionary<string, int> keyValuePairs = GetWordsFrequency(words);
            return keyValuePairs;
        }
            

        private static string ReadText(string path)
        {
            //string result = "";
            //foreach (var path in samplePathes)
            //{
            //    string text = File.ReadAllText(path);
            //    result = result +" " + text;
            //}
            string result = "";
            string text = File.ReadAllText(path);
            result = result + " " + text;

            return result;
        }

        private static string[] Split(string text)
        {
            List<string> list = new List<string>(); //"ahmed, "
            string word = ""; // "younis" 
            foreach (var ch in text)
            {
                if(ch == '\r')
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

            string[] arr=new string[list.Count];
            int i = 0;
            foreach (var item in list)
            {
                arr[i++] = item;
            }

            return arr;
        }

        private static ConcurrentDictionary<string,int> GetWordsFrequency(string[] words)
        {
            ConcurrentDictionary<string, int> dict = new ConcurrentDictionary<string, int>();
            foreach (var word in words)
            {

                dict.AddOrUpdate(word, 1, (key,oldValue) => oldValue + 1);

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

