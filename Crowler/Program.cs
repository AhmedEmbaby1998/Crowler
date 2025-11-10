using Crowler.Helpers;

namespace Crowler
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string[] filesPaths = Directory.GetFiles(basePath + "\\Samples");

            Dictionary<string, int> globalFrequency = new Dictionary<string, int>();
            object locker = new object();

            List<Task> tasks = new List<Task>();

            foreach (string path in filesPaths)
            {
                Task task = ProcessFileAsync(path, globalFrequency, locker);
                tasks.Add(task);
            }

            await Task.WhenAll(tasks.ToArray());

            PrintWordsFrequency(globalFrequency);
        }

        public static async Task ProcessFileAsync(string path, Dictionary<string, int> globalFrequency, object locker)
        {
            string text = await ReadFileAsync(path);
            string[] words = text.CustomSplit([' ', '\n']);
            
            Dictionary<string, int> localFrequency = words.CountFrequency();
            
            lock (locker)
            {
                foreach (var kvp in localFrequency)
                {
                    if (globalFrequency.ContainsKey(kvp.Key))
                        globalFrequency[kvp.Key] += kvp.Value;
                    else
                        globalFrequency[kvp.Key] = kvp.Value;
                }
            }
        }

        private static async Task<string> ReadFileAsync(string filePath)
        {
            return await File.ReadAllTextAsync(filePath);
        }

        public static void PrintWordsFrequency(Dictionary<string, int> wordsFreq)
        {
            foreach (var kvp in wordsFreq)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
        }
    
    }

}

