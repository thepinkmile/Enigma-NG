using Reqnroll;
using Xunit;

namespace EnigmaNG.Integration.Tests.Steps;

[Binding]
public sealed class SmokeSteps
{
    [Then(@"the integration test harness is operational")]
    public void ThenTheHarnessIsOperational() => Assert.True(true);
}