using VaultMind.MCP.Domain.Note;
using VaultMind.MCP.Search;

namespace VaultMind.MCP.UnitTests.Search;

public class TermIndexTests
{
  private static Note BuildNote(string path, string content)
  {
    return new Note
    {
      Path = path,
      Folder = "Folder",
      Aliases = [],
      FrontMatter = new Dictionary<string, string>(),
      RawContent = "test",
      Content = content,
      Tags = [],
      Name = "Test",
      Links = [],
      ModifiedAtUtc = DateTime.UtcNow
    };
  }


  [Fact]
  public void TermIndex_EmptyNoteList_CreatesEmptyInvertedIndex()
  {
    var notes = new List<Note>();

    var termIndex = new TermIndex(notes);

    Assert.Empty(termIndex.InvertedIndex);
  }

  [Fact]
  public void TermIndex_EmptyNoteList_CreatesEmptyWordsCount()
  {
    var notes = new List<Note>();

    var termIndex = new TermIndex(notes);

    Assert.Empty(termIndex.WordsCount);
  }

  [Fact]
  public void TermIndex_EmptyNoteList_AverageNoteLengthIsZero()
  {
    var notes = new List<Note>();

    var termIndex = new TermIndex(notes);

    Assert.Equal(0, termIndex.AverageNoteLength);
  }

  [Fact]
  public void TermIndex_EmptyNoteList_NoteCountIsZero()
  {
    var notes = new List<Note>();

    var termIndex = new TermIndex(notes);

    Assert.Equal(0, termIndex.NoteCount);
  }


  [Fact]
  public void TermIndex_OneNote_CreatesInvertedIndex()
  {
    var notes = new List<Note>
    {
      BuildNote("Path/Test", "To do or not to do")
    };

    var termIndex = new TermIndex(notes);

    Assert.Equal(("Path/Test", 2), termIndex.InvertedIndex["do"][0]);
  }

  [Fact]
  public void TermIndex_OneNote_CreatesWordsCount()
  {
    var notes = new List<Note>
    {
      BuildNote("Path/Test", "To do or not to do")
    };

    var termIndex = new TermIndex(notes);

    Assert.Equal(6, termIndex.WordsCount["Path/Test"]);
  }

  [Fact]
  public void TermIndex_OneNote_CalculateNoteCount()
  {
    var notes = new List<Note>
    {
      BuildNote("Path/Test", "To do or not to do")
    };

    var termIndex = new TermIndex(notes);

    Assert.Equal(1, termIndex.NoteCount);
  }

  [Fact]
  public void TermIndex_OneNote_CalculateAverage()
  {
    var notes = new List<Note>
    {
      BuildNote("Path/Test", "To do or not to do")
    };

    var termIndex = new TermIndex(notes);

    Assert.Equal(6, termIndex.AverageNoteLength);
  }


  [Fact]
  public void TermIndex_Notes_CreatesInvertedIndex()
  {
    var notes = new List<Note>
    {
      BuildNote("Path/Test", "To do or not to do"),
      BuildNote("Path1/Path2/Test", "docker run docker"),
      BuildNote("root", "to run or the docker")
    };

    var termIndex = new TermIndex(notes);

    Assert.Equal(("Path/Test", 2), termIndex.InvertedIndex["do"][0]);
    Assert.Equal(("Path1/Path2/Test", 2), termIndex.InvertedIndex["docker"][0]);
    Assert.Equal(("root", 1), termIndex.InvertedIndex["docker"][1]);
  }

  [Fact]
  public void TermIndex_Notes_CreatesWordsCount()
  {
    var notes = new List<Note>
    {
      BuildNote("Path/Test", "To do or not to do"),
      BuildNote("Path1/Path2/Test", "docker run docker"),
      BuildNote("root", "to run or the docker")
    };

    var termIndex = new TermIndex(notes);

    Assert.Equal(3, termIndex.WordsCount["Path1/Path2/Test"]);
    Assert.Equal(5, termIndex.WordsCount["root"]);

  }

  [Fact]
  public void TermIndex_Notes_CalculateNoteCount()
  {
    var notes = new List<Note>
    {
      BuildNote("Path/Test", "To do or not to do"),
      BuildNote("Path1/Path2/Test", "docker run docker"),
      BuildNote("root", "to run or the docker")
    };

    var termIndex = new TermIndex(notes);

    Assert.Equal(3, termIndex.NoteCount);
  }

  [Fact]
  public void TermIndex_Notes_CalculateAverage()
  {
    var notes = new List<Note>
    {
      BuildNote("Path/Test", "To do or not to do"),
      BuildNote("Path1/Path2/Test", "docker run docker"),
      BuildNote("root", "to run or the docker")
    };

    var termIndex = new TermIndex(notes);

    Assert.Equal(4.67, termIndex.AverageNoteLength, 2);
  }
}
