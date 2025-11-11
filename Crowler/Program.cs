using Crowler.Helpers;

namespace Crowler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string[] filesPaths = Directory.GetFiles(basePath + "\\Samples");
            
            Dictionary<string, int> globalFrequency = new Dictionary<string, int>();
            object locker = new object();

            List<Thread> threads = new List<Thread>();

            foreach (string path in filesPaths)
            {
                Thread th = new Thread(() =>
                {
                    ProcessFile(path, globalFrequency, locker);
                });
                threads.Add(th);
                th.Start();
            }

            foreach (Thread th in threads)
                th.Join();

            PrintWordsFrequency(globalFrequency);
        }

        public static void ProcessFile(string path, Dictionary<string, int> globalFfrequency, object locker)
        {
            string text = File.ReadAllText(path);
            string[] words = text.CustomSplit([' ', '\n']);

            Dictionary<string, int> localFrequency = words.CountFrequency();

            lock (locker)
            {
                foreach (var kvp in localFrequency)
                {
                    if (globalFfrequency.ContainsKey(kvp.Key))
                        globalFfrequency[kvp.Key] += kvp.Value;
                    else
                        globalFfrequency[kvp.Key] = kvp.Value;
                }
            }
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

