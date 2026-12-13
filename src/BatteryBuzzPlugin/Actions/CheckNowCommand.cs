namespace Loupedeck.BatteryBuzzPlugin
{
    using System;

    public class CheckNowCommand : PluginDynamicCommand
    {
        public CheckNowCommand()
            : base(
                displayName: "Check Batteries Now",
                description: "Reads all Bluetooth batteries and shows them in a banner",
                groupName: "Battery Buzz")
        {
        }

        protected override void RunCommand(String actionParameter) =>
            _ = ((BatteryBuzzPlugin)this.Plugin).CheckNowAsync();

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Check" + Environment.NewLine + "Batteries";
    }
}
