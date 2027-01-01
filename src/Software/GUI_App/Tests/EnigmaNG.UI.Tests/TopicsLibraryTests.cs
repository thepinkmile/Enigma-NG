using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.Content;
using ThePinkMile.Enigmatic.Slices.Topics;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Educational Topics ("Learn") integration: the eleven prepared topic studies load from
/// the embedded Content/topics.json, carry title/summary/metadata/sections/sources,
/// resolve their deep-links against the existing Profiles/Configurations content, and
/// render in the slice view.
/// </summary>
[Trait("Slice", "Topics")]
[Trait("Batch", "B7")]
public sealed class TopicsLibraryTests
{
    [AvaloniaFact]
    public void TopicLibrary_Loads_All_Eleven_Topic_Studies()
    {
        var topics = TopicLibrary.Load();

        Assert.Equal(11, topics.Count);
        Assert.All(topics, t =>
        {
            Assert.NotEmpty(t.Id);
            Assert.NotEmpty(t.Title);
            Assert.NotEmpty(t.Summary);   // metadata "What"
            Assert.NotEmpty(t.Sections);  // body sections survived generation
            Assert.NotEmpty(t.Sources);   // legacy flat fallback (audit W-1)

            // Owner citation policy (audit N-4/W-1): every article carries structured
            // references, none of them leaks a bare "## Sources"/"## References"
            // heading into the rendered sections, and every reference is numbered
            // from 1 with a non-empty citation.
            Assert.NotEmpty(t.References);
            Assert.DoesNotContain(t.Sections, s =>
                s.Heading.Equals("Sources", StringComparison.OrdinalIgnoreCase) ||
                s.Heading.Equals("References", StringComparison.OrdinalIgnoreCase));
            Assert.Equal(
                t.References.Select((r, i) => i + 1),
                t.References.Select(r => r.Ordinal).Order());
            Assert.All(t.References, r =>
            {
                Assert.NotEmpty(r.Citation);
                Assert.DoesNotContain("src/", r.Citation);
            });
        });

        // The structured references keep titles, URLs and licences apart.
        var caesar = topics.Single(t => t.Id == "caesar-cipher");
        Assert.Contains(caesar.References, r =>
            r.Ordinal == 1 &&
            r.Citation == "Wikipedia: Caesar cipher" &&
            r.Url == "https://en.wikipedia.org/wiki/Caesar_cipher" &&
            r.License == "CC BY-SA 4.0");
        // Title parentheticals stay part of the citation, not the licence.
        Assert.Contains(topics.Single(t => t.Id == "polish-cipher-bureau").References,
            r => r.Citation == "Wikipedia: Cipher Bureau (Poland)" && r.License == "CC BY-SA 4.0");
        // Book sources without a URL are kept as citations with notes.
        Assert.Contains(caesar.References, r => r.Url is null && r.Note is not null);

        // The six studies named in the original content-library commit…
        Assert.Contains(topics, t => t.Id == "bletchley-park-and-gccs");
        Assert.Contains(topics, t => t.Id == "polish-cipher-bureau");
        Assert.Contains(topics, t => t.Id == "enigma-in-operational-use");
        Assert.Contains(topics, t => t.Id == "allied-rotor-machines-typex-sigaba");
        Assert.Contains(topics, t => t.Id == "hebern-lineage-and-esa");
        Assert.Contains(topics, t => t.Id == "home-front-and-civilian-context");

        // …plus the five crypto-history articles added with their citations.
        Assert.Contains(topics, t => t.Id == "caesar-cipher");
        Assert.Contains(topics, t => t.Id == "al-kindi-birth-of-cryptanalysis");
        Assert.Contains(topics, t => t.Id == "the-race-to-the-rotor-machine");
        Assert.Contains(topics, t => t.Id == "people-around-the-machine");
        Assert.Contains(topics, t => t.Id == "the-long-arc");
    }

    [AvaloniaFact]
    public void Polish_Topic_Related_Links_Resolve_Against_Profiles()
    {
        var polish = TopicLibrary.Load().Single(t => t.Id == "polish-cipher-bureau");

        // The study cross-references the Rejewski/Różycki/Zygalski profiles.
        var vm = new TopicsViewModel();
        vm.Selected = polish;

        var resolved = vm.ResolvedRelated.ToDictionary(r => r.Link.Target, r => r);
        Assert.True(resolved.ContainsKey("marian-rejewski"));
        Assert.Equal("profile", resolved["marian-rejewski"].Link.Kind);
        Assert.StartsWith("Profile: ", resolved["marian-rejewski"].DisplayLabel);
        Assert.Contains("Rejewski", resolved["marian-rejewski"].DisplayLabel);
        Assert.All(resolved.Values, r => Assert.NotEmpty(r.DisplayLabel));
    }

    [AvaloniaFact]
    public void Strachey_Profile_Is_Present_In_Library_And_ViewModel()
    {
        // The content-library commit added Oliver Strachey; the regenerated
        // profiles.json must surface him in the Profiles slice.
        Assert.Contains(ProfileLibrary.Load(), p => p.Id == "oliver-strachey");

        var profiles = new ThePinkMile.Enigmatic.Slices.Profiles.ProfilesViewModel();
        Assert.Contains(profiles.Profiles, p =>
            p.Name.Contains("Strachey", StringComparison.OrdinalIgnoreCase));
    }

    [AvaloniaFact]
    public void TopicsView_Renders_Selected_Card_And_Rail()
    {
        var vm = new TopicsViewModel();
        var view = new TopicsView { DataContext = vm };
        var window = new Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        try
        {
            var texts = view.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();

            // The selected topic's title + summary render in the detail card, and the
            // rail carries all eleven topics (virtualised: assert on the item source,
            // not on realised TextBlocks).
            Assert.Contains(vm.Selected!.Title, texts);
            Assert.Contains(vm.Selected.Summary, texts);

            // Structured sources render as a numbered list at the article bottom
            // (owner citation policy, audit N-4/W-1).
            Assert.Contains(vm.Selected.References[0].NumberedLabel, texts);
            var rail = view.GetLogicalDescendants().OfType<ListBox>().Single();
            Assert.Equal(11, rail.Items.Count);

            // Selecting another topic updates the detail pane.
            var other = vm.Topics.Single(t => t.Id == "polish-cipher-bureau");
            vm.Selected = other;
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(other.Title,
                view.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void RelatedLinkActivation_Hook_Forwards_Chip_Clicks()
    {
        var vm = new TopicsViewModel();
        Content.TopicLink? activated = null;
        vm.RelatedLinkActivation = link => activated = link;

        var link = vm.Selected!.Related[0];
        vm.ActivateRelatedLink(link);

        Assert.Equal(link, activated);
    }
}
