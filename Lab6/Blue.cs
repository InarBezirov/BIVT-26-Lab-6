
using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {
        #region place for your methods (3+)

        public string[] GetWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            string[] words = Regex.Split(text, @"[^\p{L}'-]+");

            return words
                .Where(x => x != "" && x.Any(char.IsLetter))
                .ToArray();
        }

        public string[] GetNumbers(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            MatchCollection matches = Regex.Matches(
                text,
                @"(?<![\p{L}\d])-?\d+(?:[.,]\d+)?(?![\p{L}\d])"
            );

            string[] numbers = new string[matches.Count];

            for (int i = 0; i < matches.Count; i++)
                numbers[i] = matches[i].Value;

            return numbers;
        }

        public int Parse(string text)
        {
            int number = 0;
            int sign = 1;
            int i = 0;

            if (text[0] == '-')
            {
                sign = -1;
                i = 1;
            }

            for (; i < text.Length; i++)
            {
                if (text[i] == '.' || text[i] == ',')
                    break;

                if (char.IsDigit(text[i]))
                    number = number * 10 + (text[i] - '0');
            }

            return number * sign;
        }

        private string[] ExtractPlayerWords(char[] arr)
        {
            if (arr == null || arr.Length == 0)
                return Array.Empty<string>();

            string[] result = new string[arr.Length];
            int k = 0;
            string word = "";

            for (int i = 0; i < arr.Length; i++)
            {
                if (char.IsLetter(arr[i]))
                {
                    word += char.ToLower(arr[i]);
                }
                else if (word != "")
                {
                    result[k] = word;
                    k++;
                    word = "";
                }
            }

            if (word != "")
            {
                result[k] = word;
                k++;
            }

            Array.Resize(ref result, k);

            return result;
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here

            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0)
                return null;

            string[] words = text.Split(
                new[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            string[] lines = new string[words.Length];

            int k = 0;
            string line = "";

            foreach (string word in words)
            {
                if (word.Length > lineSize)
                    return null;

                if (line == "")
                {
                    line = word;
                }
                else if (line.Length + word.Length + 1 <= lineSize)
                {
                    line += " " + word;
                }
                else
                {
                    lines[k] = line;
                    k++;
                    line = word;
                }
            }

            if (line != "")
            {
                lines[k] = line;
                k++;
            }

            Array.Resize(ref lines, k);
            answer = lines;

            // end

            return answer;
        }

        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here

            if (text == null)
                return null;

            if (string.IsNullOrEmpty(sequence))
                return text;

            string[] words = text.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );

            string[] result = new string[words.Length];
            int k = 0;

            foreach (string word in words)
            {
                string cleanWord = Regex.Match(
                    word,
                    @"[\p{L}]+(?:['-][\p{L}]+)*"
                ).Value;

                if (cleanWord != "" && cleanWord.Contains(sequence))
                {
                    char last = word[word.Length - 1];

                    if (last == '.' || last == '!' || last == '?')
                    {
                        if (k > 0)
                            result[k - 1] += last;
                        else
                            result[k++] = last.ToString();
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
            (char, double)[] answer = null;

            // code here

            string[] words = GetWords(text);

            if (words == null || words.Length == 0)
                return null;

            double total = words.Length;

            answer = words
                .Select(x => char.ToLower(x[0]))
                .GroupBy(x => x)
                .Select(g => (g.Key, g.Count() / total))
                .OrderByDescending(x => x.Item2)
                .ThenBy(x => x.Item1)
                .ToArray();

            // end

            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;

            // code here

            string[] numbers = GetNumbers(text);

            if (numbers == null)
                return 0;

            foreach (string number in numbers)
            {
                answer += Parse(number);
            }

            // end

            return answer;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here

            if (symbols == null || symbols.Length == 0)
                return 0;

            words = new string[symbols.Length][];
            int[] scores = new int[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                words[i] = ExtractPlayerWords(symbols[i]);
                scores[i] = words[i].Max(x => x.Length);
            }

            int[] sorted = scores.OrderBy(x => x).ToArray();

            double median;

            if (sorted.Length % 2 == 1)
            {
                median = sorted[sorted.Length / 2];
            }
            else
            {
                median = (
                    sorted[sorted.Length / 2 - 1] +
                    sorted[sorted.Length / 2]
                ) / 2.0;
            }

            answer = scores.Max() - median;

            // end

            return answer;
        }
    }
}
