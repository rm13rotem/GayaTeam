
using GayaTeam.Services;
using Xunit;

namespace GayaTeam.Test
{

    public class OperationExecutorTests
    {
        private readonly OperationExecutor _executor = new();

        [Fact]
        public void Add_Two_Numbers()
        {
            //Act
            var result = _executor.Execute("{A} + {B}", "2", "3");

            //Assert
            Assert.Equal("5", result);
        }

        [Fact]
        public void Concat_Strings()
        {
            var result = _executor.Execute("CONCAT({A},{B})", "Hello", "World");
            Assert.Equal("HelloWorld", result);
        }

        [Fact]
        public void Length_Sum()
        {
            var result = _executor.Execute("LEN({A}) + LEN({B})", "Hi", "1234");
            Assert.Equal("6", result);
        }
    }

}