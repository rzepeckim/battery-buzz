namespace Loupedeck.BatteryBuzzPlugin
{
    using System;

    // Mutes and unmutes alerts. State 0 = alerts on, state 1 = alerts off.
    public class AlertsToggleCommand : PluginMultistateDynamicCommand
    {
        private const Int32 OnState = 0;
        private const Int32 OffState = 1;

        public AlertsToggleCommand()
            : base(
                displayName: "Battery Alerts On/Off",
                description: "Mutes or unmutes low battery alerts",
                groupName: "Battery Buzz")
        {
            this.AddState("Alerts on", "Low battery alerts are active");
            this.AddState("Alerts off", "Low battery alerts are muted");
        }

        protected override Boolean OnLoad()
        {
            this.SetCurrentState(((BatteryBuzzPlugin)this.Plugin).LoadSettings().AlertsEnabled ? OnState : OffState);
            return true;
        }

        // Label on the slot: the current state, not the action name.
        protected override String GetCommandDisplayName(String actionParameter, Int32 deviceState, PluginImageSize imageSize) =>
            "Alerts" + Environment.NewLine + (deviceState == OnState ? "ON" : "OFF");

        protected override void RunCommand(String actionParameter)
        {
            var plugin = (BatteryBuzzPlugin)this.Plugin;
            var enable = !plugin.LoadSettings().AlertsEnabled;

            plugin.SaveAlertsEnabled(enable);
            this.SetCurrentState(enable ? OnState : OffState);
            plugin.ConfirmSettingSaved();
        }
    }
}
