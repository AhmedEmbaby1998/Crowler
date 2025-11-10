using System.Text;

namespace Crowler.Helpers
{
    public static class CustomExtensions
    {
        public static string[] CustomSplit(this string text, char[] delimiters)
        {
            List<string> list = new List<string>();
            StringBuilder sb = new StringBuilder();
            foreach (char ch in text)
            {
                if (ch == '\r')
                    continue;

                if (IsDelimiter(ch, delimiters) && sb.Length > 0)
                {
                    list.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(ch);
                }
            }

            // add last word if exist
            if (sb.Length > 0)
                list.Add(sb.ToString());

            return list.ToArray();
        }

        public static Dictionary<string, int> CountFrequency(this string[] words)
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();
            foreach (string word in words)
            {
                if (dict.ContainsKey(word))
                    dict[word]++;
                else
                    dict[word] = 1;
            }
            return dict;
        }

        private static bool IsDelimiter(char ch, char[] delimiters)
        {
            foreach (var dl in delimiters)
                if (ch == dl)
                    return true;
            return false;
        }
    }

}
