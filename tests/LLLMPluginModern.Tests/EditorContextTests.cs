using LLLMPluginModern.Core.Models;
using Xunit;

namespace LLLMPluginModern.Tests
{
    public class EditorContextTests
    {
        private static EditorContext Context(string file, string selection, bool available = true)
        {
            return new EditorContext { IsAvailable = available, FilePath = file, SelectedText = selection };
        }

        [Theory]
        [InlineData(@"C:\a.cs", "old", @"C:\a.cs", "new", true)]   // a new selection always wins
        [InlineData(@"C:\a.cs", "old", @"C:\a.cs", "", false)]     // back without a selection: keep the conversation's code
        [InlineData(@"C:\a.cs", "old", @"c:\A.cs", "", false)]     // Windows paths ignore case
        [InlineData(@"C:\a.cs", "old", @"C:\b.cs", "", true)]      // another file
        [InlineData(@"C:\a.cs", "", @"C:\a.cs", "", true)]         // nothing to keep: follow the caret
        public void Switches_to_the_new_context_when_it_should(string file, string selection, string nextFile, string nextSelection, bool expected)
        {
            Assert.Equal(expected, Context(file, selection).ShouldSwitchTo(Context(nextFile, nextSelection)));
        }

        [Fact]
        public void Keeps_the_context_when_no_document_is_open()
        {
            Assert.False(Context(@"C:\a.cs", "old").ShouldSwitchTo(Context("", "", available: false)));
            Assert.False(Context(@"C:\a.cs", "old").ShouldSwitchTo(null));
        }
    }
}
