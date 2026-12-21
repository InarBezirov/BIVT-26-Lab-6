using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)

        public string[] GetWords(string text)
        {
            return Regex.Matches(text, @"(?<![\p{L}\d])\p{L}+(?:['`-]\p{L}+)*(?![\p{L}\d])")
                        .Select(m => m.Value)
                        .ToArray();
        }

        public string[] GetNumbers(string text)
        {
            return Regex.Matches(text, @"(?<![\p{L}\d])-?\d+(?:[.,]\d+)?(?![\p{L}\d]|[.,]\d)")
                        .Select(m => m.Value)
                        .ToArray();
        }

        public int Parse(string text)
        {
            int sign = 1;
            int i = 0;
            int result = 0;

            if (text.Length > 0 && text[0] == '-')
            {
                sign = -1;
                i = 1;
            }

            while (i < text.Length && text[i] >= '0' && text[i] <= '9')
            {
                result = result * 10 + (text[i] - '0');
                i++;
            }

            return sign * result;
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = Array.Empty<string>();

            // code here
            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string[] lines = new string[words.Length];
            int count = 0;
            StringBuilder line = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                if (line.Length == 0)
                {
                    line.Append(words[i]);
                }
                else if (line.Length + 1 + words[i].Length <= lineSize)
                {
                    line.Append(' ').Append(words[i]);
                }
                else
                {
                    lines[count] = line.ToString();
                    count++;
                    line.Clear();
                    line.Append(words[i]);
                }
            }

            if (line.Length > 0)
            {
                lines[count] = line.ToString();
                count++;
            }

            answer = lines.Take(count).ToArray();
            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = "";

            // code here
            if (string.IsNullOrEmpty(sequence))
                return text;

            string[] tokens = text.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );

            string[] result = new string[tokens.Length];
            int k = 0;

            for (int i = 0; i < tokens.Length; i++)
            {
                string word = tokens[i];

                string core = Regex.Match(
                    word,
                    @"[\p{L}]+(?:['-][\p{L}]+)*"
                ).Value;

                if (core != "" && core.Contains(sequence))
                {
                    char last = word[word.Length - 1];

                    if (last == '.' || last == '!' || last == '?')
                    {
                        result[k] = last.ToString();
                        k++;
                    }
                }
                else
                {
                    result[k] = word;
                    k++;
                }
            }

            answer = string.Join(" ", result.Take(k)).Trim();
            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = Array.Empty<(char, double)>();

            // code here
            string[] words = GetWords(text);

            answer = words
                .GroupBy(w => w.ToLower()[0])
                .Select(g => (g.Key, (double)g.Count() / words.Length))
                .OrderByDescending(t => t.Item2)
                .ThenBy(t => t.Item1 == 'ё' ? 'е' + 0.5 : t.Item1)
                .ToArray();
            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;

            // code here
            string[] numbers = GetNumbers(text);

            for (int i = 0; i < numbers.Length; i++)
                answer += Parse(numbers[i]);
            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = Array.Empty<string[]>();

            // code here
            words = symbols
                .Select(s => Regex.Matches(new string(s), @"\p{L}+")
                                  .Select(m => m.Value)
                                  .ToArray())
                .ToArray();

            int[] scores = words.Select(w => w.Length).OrderBy(x => x).ToArray();
            int n = scores.Length;

            if (n > 0)
            {
                double median = n % 2 == 1
                    ? scores[n / 2]
                    : (scores[n / 2 - 1] + scores[n / 2]) / 2.0;

                answer = scores[n - 1] - median;
            }
            // end

            return answer;
        }
    }
}
