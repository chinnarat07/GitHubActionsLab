using GitHubActionsLab;
using Xunit;

namespace GitHubActionsLab.Tests;

public class UnitTest1
{
    [Fact]
    public void Add_TwoNumbers_ReturnsFive()
    {
        var calculator = new Calculator();

        var result = calculator.Add(2, 3);

        Assert.Equal(5, result);
    }
}