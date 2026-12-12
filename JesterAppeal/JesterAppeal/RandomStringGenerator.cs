
using System.Text;

namespace JesterAppeal;


public sealed class RandomStringGenerator
{
    private const int MinSentences = 3;
    private const int MaxSentences = 5;

    private const int StateSentenceChance = 25;
    private const int LocationInsertionChance = 25;

    private const int SelfDeprecatingFragmentChance      = 70;
    private const int ExtraSelfDeprecatingFragmentChance = 15;
    
    private const int BoundaryCorruptionChance = 42;
    private const int WordCorruptionChance = 16;
    private const int JoinAfterCorruptionChance = 65;

    private const int HexFragmentChance = 65;

    private const int ExtraKaomojiChance = 70;
    private const int ThirdKaomojiChance = 25;

    private const int MinHexLength = 2;
    private const int MaxHexLength = 8;

    private const int MinSymbolCount = 1;
    private const int MaxSymbolCount = 4;


    public string Generate()
    {
        var sentenceCount = Random.Shared.Next(
                                               MinSentences,
                                               MaxSentences + 1);

        var sentences = new string[sentenceCount];

        for (var i = 0; i < sentenceCount; i++)
        {
            sentences[i] = GenerateSemanticSentence();
        }

        InjectSelfDeprecatingFragments(sentences);

        var result = new StringBuilder();

        for (var i = 0; i < sentences.Length; i++)
        {
            result.Append(CorruptSentence(sentences[i]));

            if (i < sentences.Length - 1)
            {
                result.AppendLine();
            }
        }

        return InjectKaomojis(
                              result.ToString(),
                              GenerateKaomojiCount());
    }


    private static string GenerateSemanticSentence()
    {
        var subject = Pick(WordConstants.Subjects);

        var sentence = Random.Shared.Next(100) < StateSentenceChance
            ? $"{subject} remained {Pick(WordConstants.States)}"
            : $"{subject} {Pick(WordConstants.Actions)} {Pick(WordConstants.Objects)}";

        if (Random.Shared.Next(100) < LocationInsertionChance)
        {
            sentence += $" {Pick(WordConstants.Locations)}";
        }

        return $"{sentence}.";
    }
    
    /// <summary>
    /// Внедряет случайные self-deprecating фрагменты
    /// в произвольные предложения сообщения.
    /// </summary>
    private static void InjectSelfDeprecatingFragments(string[] sentences)
    {
        var chance = Random.Shared.Next(100);

        var fragmentCount = chance switch
                            {
                                < SelfDeprecatingFragmentChance                                      => 1,
                                < SelfDeprecatingFragmentChance + ExtraSelfDeprecatingFragmentChance => 2,
                                _                                                                    => 0
                            };

        if (fragmentCount == 0)
        {
            return;
        }

        var indexes = Enumerable.Range(0, sentences.Length).ToArray();

        for (var i = indexes.Length - 1; i > 0; i--)
        {
            var j = Random.Shared.Next(i + 1);
            (indexes[i], indexes[j]) = (indexes[j], indexes[i]);
        }

        for (var i = 0; i < fragmentCount; i++)
        {
            var sentenceIndex = indexes[i];

            sentences[sentenceIndex] = InsertSelfDeprecatingFragment(sentences[sentenceIndex]);
        }
    }
    
    private static string InsertSelfDeprecatingFragment(string sentence)
    {
        var boundaries = new List<int>();

        for (var i = 1; i < sentence.Length - 1; i++)
        {
            if (sentence[i] == ' ')
            {
                boundaries.Add(i + 1);
            }
        }

        if (boundaries.Count == 0)
        {
            return sentence;
        }

        var position = boundaries[
                                  Random.Shared.Next(boundaries.Count)];

        var fragment = Pick(WordConstants.SelfDeprecatingActions);

        return sentence.Insert(
                               position,
                               $"[{fragment}] ");
    }
    
    private static string CorruptSentence(string sentence)
    {
        var words = sentence.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries);

        var result = new StringBuilder(sentence.Length + 64);

        for (var i = 0; i < words.Length; i++)
        {
            if (i > 0)
            {
                result.Append(' ');

                if (Random.Shared.Next(100) < BoundaryCorruptionChance)
                {
                    result.Append(GenerateCorruptionFragment());

                    if (Random.Shared.Next(100) >= JoinAfterCorruptionChance)
                    {
                        result.Append(' ');
                    }
                }
            }

            var word = words[i];

            if (Random.Shared.Next(100) < WordCorruptionChance)
            {
                word = CorruptWord(word);
            }

            result.Append(word);
        }

        return result.ToString();
    }
    
    private static string CorruptWord(string word)
    {
        var wordEnd = word.Length;

        while (wordEnd > 0 && !char.IsLetterOrDigit(word[wordEnd - 1]))
        {
            wordEnd--;
        }

        if (wordEnd < 4)
        {
            return word;
        }

        var position = Random.Shared.Next(2, wordEnd - 1);
        var corruption = GenerateCorruptionFragment();

        return string.Concat(
            word.AsSpan(0, position),
            corruption,
            word.AsSpan(position));
    }

    private static string GenerateCorruptionFragment()
    {
        return Random.Shared.Next(100) < HexFragmentChance
            ? GenerateHexFragment()
            : GenerateSymbolSequence();
    }
    
    private static string GenerateHexFragment()
    {
        var length = Random.Shared.Next(
            MinHexLength,
            MaxHexLength + 1);

        Span<char> value = stackalloc char[length];

        for (var i = 0; i < length; i++)
        {
            value[i] = WordConstants.HexCharacters[
                Random.Shared.Next(WordConstants.HexCharacters.Length)];
        }

        return $"<0x{new string(value)}*0";
    }
    
    private static string GenerateSymbolSequence()
    {
        var length = Random.Shared.Next(
            MinSymbolCount,
            MaxSymbolCount + 1);

        Span<char> value = stackalloc char[length];

        for (var i = 0; i < length; i++)
        {
            value[i] = WordConstants.SpecialCharacters[
                Random.Shared.Next(WordConstants.SpecialCharacters.Length)];
        }

        return new string(value);
    }
    
    private static int GenerateKaomojiCount()
    {
        var count = 1;

        if (Random.Shared.Next(100) < ExtraKaomojiChance)
        {
            count++;
        }

        if (Random.Shared.Next(100) < ThirdKaomojiChance)
        {
            count++;
        }

        return count;
    }
    
    private static string InjectKaomojis(string message, int count)
    {
        var result = new StringBuilder(message);

        for (var i = 0; i < count; i++)
        {
            var text = result.ToString();
            var words = FindWordRanges(text);

            if (words.Count > 0 && Random.Shared.Next(100) < 75)
            {
                var word = words[Random.Shared.Next(words.Count)];

                var position = Random.Shared.Next(
                    word.Start + 2,
                    word.End - 1);

                result.Insert(position, Pick(WordConstants.Kaomojis));

                continue;
            }

            var boundaries = FindWordBoundaries(text);

            if (boundaries.Count == 0)
            {
                result.Append(Pick(WordConstants.Kaomojis));
                continue;
            }

            var boundary = boundaries[
                Random.Shared.Next(boundaries.Count)];

            result.Insert(boundary, Pick(WordConstants.Kaomojis));
        }

        return result.ToString();
    }
    
    private static List<(int Start, int End)> FindWordRanges(string text)
    {
        var result = new List<(int Start, int End)>();

        var index = 0;

        while (index < text.Length)
        {
            if (!char.IsLetterOrDigit(text[index]))
            {
                index++;
                continue;
            }

            var start = index;

            while (index < text.Length &&
                   (char.IsLetterOrDigit(text[index]) ||
                    text[index] is '\'' or '’'))
            {
                index++;
            }

            if (index - start >= 4)
            {
                result.Add((start, index));
            }
        }

        return result;
    }

    private static List<int> FindWordBoundaries(string text)
    {
        var result = new List<int>();

        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                result.Add(i + 1);
            }
        }

        return result;
    }
    
    
    private static string Pick(string[] values)
    {
        return values[Random.Shared.Next(values.Length)];
    }
}
