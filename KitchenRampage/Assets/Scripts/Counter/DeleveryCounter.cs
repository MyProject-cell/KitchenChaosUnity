using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleveryCounter : BaseCounter
{
    public static DeleveryCounter Instance { get; private set; }


    private void Awake()
    {
        Instance = this;
    }

    public override void Interact(Player player)
    {
        if (player.HasKitchenObject())
        {
            if(player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
            {
                // Only accept plate
                DeleveryManager.Instance.DeliverRecipe(plateKitchenObject);
                player.GetKitchenObject().DestroySelf();
            }
        }
    }
}
