using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Slices.LiveModel;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Live Model slice tests: proves the <c>ThePinkMile.Enigmatic.Models</c> simulator is wired correctly to
/// the UI view-model (golden vector, clear/reset, view instantiation).
/// </summary>
public class LiveModelUiTests
{
    [AvaloniaFact]
    public void LiveModel_Default_EnigmaI_Matches_Golden_Vector()
    {
        var vm = new LiveModelViewModel();
        foreach (var c in "AAAAA") vm.PressKey(c);

        Assert.Equal("AAAAA", vm.PlaintextLog);
        Assert.Equal("BDZGO", vm.CiphertextLog); // oracle-verified classic vector
        Assert.Equal("O", vm.LitLamp);
    }

    [AvaloniaFact]
    public void LiveModel_Clear_Resets_Logs_And_Rotor_Positions()
    {
        var vm = new LiveModelViewModel();
        vm.PressKey('H');
        vm.PressKey('E');
        vm.Clear();

        Assert.Equal(string.Empty, vm.PlaintextLog);
        Assert.Equal(string.Empty, vm.CiphertextLog);
        Assert.Equal("AAA", vm.RotorPositions);
    }

    [AvaloniaFact]
    public void LiveModel_NonLetter_Keys_Are_Ignored()
    {
        var vm = new LiveModelViewModel();
        vm.PressKey('1');
        vm.PressKey(' ');
        Assert.Equal(string.Empty, vm.PlaintextLog);
    }

    [AvaloniaFact]
    public void LiveModelView_Instantiates_With_DataContext()
    {
        var view = new LiveModelView { DataContext = new LiveModelViewModel() };
        Assert.NotNull(view.Content);
    }
}