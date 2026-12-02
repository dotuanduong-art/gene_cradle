using Gene.UI;
using NUnit.Framework;

namespace Gene.Tests.PlayMode
{
    /// <summary>
    /// Boot opens the title screen (which pauses) on start. The older tests load Boot and drive the player directly,
    /// so every PlayMode test starts with the title off; UiFlowPlayTests turns it back on for itself.
    /// </summary>
    [SetUpFixture]
    public class UiTestSetup
    {
        [OneTimeSetUp]
        public void TitleOff() => UIRouter.OpenTitleOnStart = false;
    }
}
