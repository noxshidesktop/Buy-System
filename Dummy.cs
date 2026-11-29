using MSCLoader;

namespace BuySystemLib
{
    public class BuySystemDummy : Mod
    {
        public override string ID => "BuySystem (Dummmy)";
        public override string Author => "null";
        public override string Version => "null";
        public override Game SupportedGames => Game.MySummerCar_And_MyWinterCar;

        public override void ModSetup()
        {
            SetupFunction(Setup.OnMenuLoad, Mod_OnMenuLoad);
        }

        private void Mod_OnMenuLoad()
        {
            ModUI.ShowMessage("BuySystem is a reference, not a mod.\nMove BuySystem.dll from Mods to Mods/References.");
        }
    }
}