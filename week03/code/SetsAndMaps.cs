using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class SetsAndMaps
{
    /// <summary>
    /// The words parameter contains a list of two character
    /// words (lower case, no duplicates). Using sets, find an O(n)
    /// solution for returning all symmetric pairs of words.
    ///
    /// For example, if words was: [am, at, ma, if, fi], we would return :
    ///
    /// ["am & ma", "if & fi"]
    ///
    /// The order of the array does not matter, nor does the order of the specific words in each string in the array.
    /// at would not be returned because ta is not in the list of words.
    ///
    /// As a special case, if the letters are the same (example: 'aa') then
    /// it would not match anything else (remember the assumption above
    /// that there were no duplicates) and therefore should not be returned.
    ///
    /// An array of 2-character words (lowercase, no duplicates)
    /// </summary>
    public static string[] FindPairs(string[] words)
    {
        var wordSet = new HashSet<string>(words);
        var result = new List<string>();
        var addedPairs = new HashSet<string>();

        foreach (var word in words)
        {
            if (word[0] == word[1]) continue; // Skip double letter words like "aa"

            var reversed = new string(new[] { word[1], word[0] });
            if (wordSet.Contains(reversed))
            {
                // Create consistent pair string so we don't add duplicates in reverse order
                var pair = string.Compare(word, reversed) < 0 ? $"{word} & {reversed}" : $"{reversed} & {word}";

                if (!addedPairs.Contains(pair))
                {
                    addedPairs.Add(pair);
                    result.Add(pair);
                }
            }
        }
        return result.ToArray();
    }

    /// <summary>
    /// Read a census file and summarize the degrees (education)
    /// earned by those contained in the file. The summary
    /// should be stored in a dictionary where the key is the
    /// degree earned and the value is the number of people that
    /// have earned that degree. The degree information is in
    /// the 4th column of the file. There is no header row in the
    /// file.
    /// </summary>
    /// <param name="filename">The name of the file to read</param>
    /// <returns>Dictionary with degree names as keys and counts as values</returns>
    public static Dictionary<string, int> SummarizeDegrees(string filename)
    {
        var degrees = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in File.ReadLines(filename))
        {
            var fields = line.Split(',');

            if (fields.Length > 3)
            {
                var degree = fields[3].Trim();

                if (!string.IsNullOrEmpty(degree))
                {
                    if (degrees.TryGetValue(degree, out int count))
                        degrees[degree] = count + 1;
                    else
                        degrees[degree] = 1;
                }
            }
        }
        return degrees;
    }

    /// <summary>
    /// Determine if 'word1' and 'word2' are anagrams. An anagram
    /// is when the same letters in a word are re-organized into a
    /// new word. A dictionary is used to solve the problem.
    ///
    /// Examples:
    /// is_anagram("CAT","ACT") would return true
    /// is_anagram("DOG","GOOD") would return false because GOOD has 2 O's
    ///
    /// Important Note: When determining if two words are anagrams, you
    /// should ignore any spaces. You should also ignore cases. For
    /// example, 'Ab' and 'Ba' should be considered anagrams
    /// </summary>
    public static bool IsAnagram(string word1, string word2)
    {
        var w1 = new string(word1.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLowerInvariant();
        var w2 = new string(word2.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLowerInvariant();
        var dict = new Dictionary<char, int>();

        // Count characters in w1
        foreach (var c in w1)
        {
            if (dict.ContainsKey(c))
                dict[c]++;
            else
                dict[c] = 1;
        }

        // Subtract character counts using w2
        foreach (var c in w2)
        {
            if (!dict.ContainsKey(c))
                return false; // Character in w2 not in w1

            dict[c]--;
            if (dict[c] < 0)
                return false; // More occurrences in w2 than w1
        }

        // Check if all counts are zero
        return dict.Values.All(count => count == 0);
    }
}