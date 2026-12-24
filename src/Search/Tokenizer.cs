namespace VaultMind.MCP.Search;


internal static class Tokenizer
{
    public static List<string> Tokenize(string text)
    {
        var result = new List<string>();

        var current = "";
        for (int i = 0; i < text.Length; i++)
        {
            if ((char.IsWhiteSpace(text[i])
                || !char.IsLetterOrDigit(text[i]))
                && current.Length > 0)
            {
                result.Add(current.ToLowerInvariant());
                current = "";
                continue;
            }


            if (!char.IsLetterOrDigit(text[i]))
            {
                continue;
            }

            current += text[i];
        }

        if (current.Length > 0)
        {
            result.Add(current.ToLowerInvariant());
        }

        return result;
    }
}
