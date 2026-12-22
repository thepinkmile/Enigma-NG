namespace ThePinkMile.Enigmatic.Models.Tests;

public class AlphabetTests
{
    [Fact]
    public void BuiltIn_Alphabets_Have_Expected_Sizes()
    {
        Assert.Equal(10, MachineAlphabet.Numeric10.Size);
        Assert.Equal(26, MachineAlphabet.Alpha26.Size);
        Assert.Equal(64, MachineAlphabet.Base64_64.Size);
    }

    [Theory]
    [InlineData('a', 0)]
    [InlineData('A', 0)]
    [InlineData('z', 25)]
    [InlineData('+', 62)]
    [InlineData('/', 63)]
    public void IndexOf_Is_Case_Insensitive(char value, int expected)
    {
        Assert.Equal(expected, MachineAlphabet.Base64_64.IndexOf(value));
    }

    [Fact]
    public void IndexOf_Returns_MinusOne_For_Absent_Character()
    {
        Assert.Equal(-1, MachineAlphabet.Numeric10.IndexOf('A'));
    }

    [Fact]
    public void Constructor_Rejects_Duplicate_Characters()
    {
        Assert.Throws<ArgumentException>(() => new MachineAlphabet("bad", "Bad", "AAB"));
    }

    [Fact]
    public void At_Rejects_Out_Of_Range()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MachineAlphabet.Alpha26.At(26));
        Assert.Throws<ArgumentOutOfRangeException>(() => MachineAlphabet.Alpha26.At(-1));
    }
}