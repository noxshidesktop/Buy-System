using System;
using UnityEngine;
using HutongGames.PlayMaker;


namespace BuySystemLib
{
    public class BuySystem : MonoBehaviour
    {
        public float price = 100f;
        public string label = "Item";
        public float interactDistance = 1.5f;
        public bool oneTime = false;
        public Action onBought;
        bool bought = false;

        FsmFloat money;
        FsmBool guiBuy;
        FsmString guiText;
        bool looking;
        bool wasLooking;
        Camera cam;
        string itemText;

        void Start()
        {
            cam = Camera.main;
            money = FsmVariables.GlobalVariables.FindFsmFloat("PlayerMoney");
            guiBuy = FsmVariables.GlobalVariables.FindFsmBool("GUIbuy");
            guiText = FsmVariables.GlobalVariables.FindFsmString("GUIinteraction");
            itemText = price + " mk";
        }

        void Update()
        {
            if (cam == null) return;
            if (bought) return;
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));
            looking = Physics.Raycast(ray, out hit, interactDistance) && hit.collider.transform.IsChildOf(transform);

            if (looking)
            {
                guiBuy.Value = true;
                guiText.Value = label + " " + price + " mk";
            }
            else if (wasLooking)    
            {
                guiBuy.Value = false;
                guiText.Value = "";
            }
            wasLooking = looking;

            if (looking && Input.GetMouseButtonDown(0)) TryBuy();
        }

        void TryBuy()
        {
            if (money.Value < price)
            {
                guiText.Value = "NOT ENOUGH MONEY";
                return;
            }
            bought = true;
            guiBuy.Value = false;
            guiText.Value = "";
            money.Value -= price;
            if (onBought != null) onBought();
            if (oneTime) Destroy(gameObject);
        }
    }
}