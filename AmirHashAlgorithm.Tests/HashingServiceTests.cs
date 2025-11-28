using System;
using AmirHashAlgorithm.Services;
using Xunit;

namespace AmirHashAlgorithm.Tests
{
    public class HashingServiceTests
    {
        private readonly HashingService _service = new();

        [Fact]
        public void ComputeSha256_ReturnsHexHash_ForPlainText()
        {
            var result = _service.ComputeSha256("hello");

            Assert.Equal("2cf24dba5fb0a30e26e83b2ac5b9e29e1b161e5c1fa7425e73043362938b9824", result);
        }

        [Fact]
        public void ComputeSha256_AppendsSalt_WhenProvided()
        {
            var result = _service.ComputeSha256("hello", "123");

            Assert.Equal("194890c8b747bb88bc29552f4b1feb5d7bfd4bfa2d563ca5f2f2f54d10ef8c13", result);
        }

        [Fact]
        public void ComputeSha256_ThrowsForEmptyInput()
        {
            Assert.Throws<ArgumentException>(() => _service.ComputeSha256("   "));
        }

        [Fact]
        public void ComputeSha256_ThrowsForNull()
        {
            Assert.Throws<ArgumentNullException>(() => _service.ComputeSha256(null!));
        }
    }
}
