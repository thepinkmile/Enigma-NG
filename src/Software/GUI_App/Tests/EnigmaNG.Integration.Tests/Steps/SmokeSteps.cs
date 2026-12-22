using Reqnroll;
using Xunit;

namespace ThePinkMile.Enigmatic.Integration.Tests.Steps;

[Binding]
public sealed class SmokeSteps
{
    [Then(@"the integration test harness is operational")]
    public void ThenTheHarnessIsOperational() => Assert.True(true);
}