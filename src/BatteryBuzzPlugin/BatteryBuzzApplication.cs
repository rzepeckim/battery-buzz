namespace Loupedeck.BatteryBuzzPlugin
{
    using System;

    // Options+ expects a ClientApplication type in every plugin assembly, even universal ones.
    // This plugin is not tied to any application, so it reports no process or bundle.
    public class BatteryBuzzApplication : ClientApplication
    {
        protected override String GetProcessName() => "";

        protected override String GetBundleName() => "";

        public override ClientApplicationStatus GetApplicationStatus() => ClientApplicationStatus.Unknown;
    }
}
