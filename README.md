BuySystem

A lightweight/optimised utility API that instantly gives your modded objects a fully working, interactive "buy" system.

What it adds?

- A component that handles raycasting, checks the player's money (PlayerMoney FSM), and updates the GUI text automatically.

- Custom callbacks to execute code when an item is bought (e.g., making the item pickable).

How to use:

- Install the .dll file from here

- Add it as a Reference in your mod project/visual studio project

- Add using BuySystemLib;

- Have your GameObject ready (it must have a Collider, like a BoxCollider)

- Add it as a reference to MSC or MWC

- After loading your object, add the BuySystem component to it:

```csharp
BuySystem buy = myObject.AddComponent<BuySystem>();
buy.price = 500f;
buy.label = "Custom Part";
buy.oneTime = true; // Set to false if you want it to stay in the world
```

- Advanced Option (Making it Pickable after buying):
  If you want the player to buy an item and then be able to pick it up (instead of it disappearing), set oneTime to false and use the onBought action:

```csharp
buy.oneTime = false;
buy.onBought = () => 
{
    MSCExtensions.MakePickable(myObject);
};
```

- Popular option:

```csharp
using MSCLoader;
using UnityEngine;
using BuySystemLib;

namespace test
{
    public class test : Mod
    {
        public override string ID => "test"; // Your (unique) mod ID 
        public override string Name => "test"; // Your mod name
        public override string Author => "panimen"; // Name of the Author (your name)
        public override string Version => "1.0"; // Version
        public override string Description => ""; // Short description of your mod 
        public override Game SupportedGames => Game.MySummerCar_And_MyWinterCar;

        public override void ModSetup()
        {
            SetupFunction(Setup.OnLoad, Mod_OnLoad);
            SetupFunction(Setup.ModSettings, Mod_Settings);
        }

        private void Mod_Settings()
        {
            // All settings should be created here. 
            // DO NOT put anything that isn't settings or keybinds in here!
        }

        private void Mod_OnLoad()
        {
            GameObject myCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            myCube.name = "testCube";
            myCube.transform.localPosition = new Vector3(5f, 0f, 5f);
            myCube.transform.localScale = new Vector3(1f, 1f, 1f);
            myCube.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
            myCube.AddComponent<Rigidbody>();
            myCube.AddComponent<BoxCollider>();
            BuySystemLib.BuySystem buy = myCube.AddComponent<BuySystem>();
            buy.price = 1000f;
            buy.label = "test Cube";
            buy.onBought = () =>
            {
                MSCExtensions.MakePickable(myCube);
            };
        }
    }
}
