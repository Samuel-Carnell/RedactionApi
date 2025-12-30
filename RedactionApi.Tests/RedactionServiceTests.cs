using RedactionApi.Services;

namespace RedactionApi.Tests
{
    public class RedactionServiceTests
    {
        private readonly IRedactionService _service;

        public RedactionServiceTests()
        {
            var wordsToRedact = new[] { "Dog", "Cat", "Snake", "Dolphin", "Mammal" };
            _service = new RedactionService(wordsToRedact);
        }

        [Fact]
        public void Redact_EmptyInput_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, _service.Redact(string.Empty));
        }

        [Fact]
        public void Redact_NullInput_ReturnsNull()
        {
            Assert.Null(_service.Redact(null));
        }


        [Theory]
        [InlineData("dog-like", "REDACTED-like")]
        [InlineData("(Dog)", "(REDACTED)")]
        [InlineData("dog's", "REDACTED's")]
        [InlineData("Cat!", "REDACTED!")]
        [InlineData("The dog, cat, and dolphin are friends.", "The REDACTED, REDACTED, and REDACTED are friends.")]
        [InlineData("Snake? Yes, Snake!", "REDACTED? Yes, REDACTED!")]
        [InlineData("A Mammal-like creature", "A REDACTED-like creature")]
        [InlineData("The Dog-Cat-Snake combo", "The REDACTED-REDACTED-REDACTED combo")]
        public void Redact_WordsWithPunctuation_ReplacedCorrectly(string input, string expected)
        {
            Assert.Equal(expected, _service.Redact(input));
        }

        [Theory]
        [InlineData("DogSnake", "DogSnake")]
        [InlineData("catalog", "catalog")]
        [InlineData("snakeskin", "snakeskin")]
        [InlineData("Dolphinarium", "Dolphinarium")]
        [InlineData("mammalian traits", "mammalian traits")]
        [InlineData("Hello world!", "Hello world!")]
        [InlineData("Dog123", "Dog123")]
        [InlineData("Catapult", "Catapult")]
        [InlineData("Snake_Charmer", "Snake_Charmer")]
        [InlineData("Dolphins", "Dolphins")]
        [InlineData("DOGCAT", "DOGCAT")]
        [InlineData("C@t", "C@t")]
        public void Redact_NoWords_ShouldRemainUnchanged(string input, string expected)
        {
            Assert.Equal(expected, _service.Redact(input));
        }
    }
}
