namespace Loupedeck.BatteryBuzzPlugin
{
    using System;

    public class TestAlertCommand : PluginDynamicCommand
    {
        public TestAlertCommand()
            : base(
                displayName: "Test Alert",
                description: "Plays a low battery alert as if a device had just dropped below the threshold",
                groupName: "Battery Buzz")
        {
        }

        protected override void RunCommand(String actionParameter) =>
            _ = ((BatteryBuzzPlugin)this.Plugin).TestAlertAsync();

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Test" + Environment.NewLine + "Alert";
    }
}
