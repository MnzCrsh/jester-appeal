using System.Text;

namespace JesterAppeal;

public class RandomStringGenerator
{
    private const int MinFragments = 24;
    private const int MaxFragments = 72;

    private const int MinHexLength = 2;
    private const int MaxHexLength = 8;
    
    private const int RandomThreshold = 100;
    
    private static readonly char[] SpecialCharacters = ['[', ']', '<', '>', '/', '\\', '|', '*'];
    
    private static readonly char[] HexCharacters =
    [
        '0', '1', '2', '3', '4', '5', '6', '7',
        '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'
    ];
    
    private static readonly string[] Kaomojis =
    [
        "(◕‿◕✿)",
        "(｡◕‿◕｡)",
        "(✿◠‿◠)",
        "(≧◡≦)",
        "(๑˃ᴗ˂)ﻭ",
        "(｡♥‿♥｡)",
        "(づ｡◕‿‿◕｡)づ",
        "(ノ◕ヮ◕)ノ*:･ﾟ✧",
        "(￣▽￣)",
        "(☞ﾟヮﾟ)☞",
        "ʕ•ᴥ•ʔ",
        "(T_T)",
        "(´・ω・`)",
        "(╯°□°)╯︵ ┻━┻",
        "(´;ω;`)",
        "(ˊ̥̥̥̥̥ᗣˋ̥̥̥̥̥)",
        "(つ﹏⊂)",
        "(づ╥﹏╥)づ",
        "( ˶ˆᗜˆ˵ )",
        "(⁄ ⁄>⁄◡⁄<⁄ ⁄)",
        "( ⁄ʘ⁄ ⁄ ⁄ʘ⁄)",
        "₍^. .^₎⟆",
        "ദ്ദി*ˊᗜˋ*)",
        "(*ˊᗜˋ*)",
        "✿(◠‿◠)✿",
        "Miss you! Come back soon (｡•́‿•̀｡)♡",
        "Just wanted to say hi~ hope you're doing great! (˘▽˘)♪",
        "Heart kaomoji crush reply (◕ᴗ◕)♡ butterflies",
    ];
    
    public string Generate()
    {
        var fragmentCount = Random.Shared.Next(MinFragments, MaxFragments + 1);

        var result = new StringBuilder();

        for (var i = 0; i < fragmentCount; i++)
        {
            var category = Random.Shared.Next(RandomThreshold);
            var fragment = category switch
                           {
                               < 80 => GenerateSpecialCharacter(),
                               < 99 => GenerateHexNumber(),
                               _    => GenerateKaomoji()
                           };

            result.Append(fragment);
        }

        return result.ToString();
    }
    
    private static string GenerateSpecialCharacter() => SpecialCharacters[Random.Shared.Next(SpecialCharacters.Length)].ToString();
    
    private static string GenerateHexNumber()
    {
        var length = Random.Shared.Next(MinHexLength, MaxHexLength + 1);
        Span<char> value = stackalloc char[length];
        for (var i = 0; i < length; i++)
        {
            value[i] = HexCharacters[Random.Shared.Next(HexCharacters.Length)];
        }
        return $"0x{new string(value)}";
    }
    
    private static string GenerateKaomoji() => Kaomojis[Random.Shared.Next(Kaomojis.Length)];
}
