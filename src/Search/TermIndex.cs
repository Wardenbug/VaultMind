using VaultMind.MCP.Domain.Note;

namespace VaultMind.MCP.Search;

internal sealed class TermIndex
{
  public Dictionary<string, List<(string NotePath, int Count)>> InvertedIndex { get; } = new();
  public Dictionary<string, int> WordsCount { get; } = new();

  public double AverageNoteLength { get; } = 0;
  public int NoteCount { get; } = 0;

  public TermIndex(IReadOnlyList<Note> notes)
  {
    NoteCount = notes.Count;
    foreach (var note in notes)
    {
      var countPerToken = new Dictionary<string, int>();
      var tokens = Tokenizer.Tokenize(note.Content);

      foreach (var token in tokens)
      {
        if (!countPerToken.TryGetValue(token, out var count))
        {
          countPerToken[token] = 1;
        }
        else
        {
          countPerToken[token] = count + 1;
        }
      }

      foreach (var (key, value) in countPerToken)
      {
        if (InvertedIndex.TryGetValue(key, out var values))
        {
          values.Add((note.Path, value));
        }
        else
        {
          InvertedIndex[key] = new()
          {
            (note.Path, value)
          };
        }
      }

      WordsCount[note.Path] = tokens.Count;
    }

    int all = WordsCount.Values.Sum();

    if (notes.Count > 0)
    {
      AverageNoteLength = (double)all / notes.Count;
    }
  }
}
