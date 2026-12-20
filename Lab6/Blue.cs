
            if (text == null)
                return null;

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
