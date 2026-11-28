using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CountainerCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    public event EventHandler OnPlayerGrapObject;

    public override void Interact(Player player)
    {
        // si il a pas de objet dans les main on lui donne un objet 
        if(!player.HasKitchenObject())
        {
            // Crée une nouvelle tomate et la place comme enfant du point sur le comptoir.
            KitchenObject.SpawnKitchenObject(kitchenObjectSO,player);
            OnPlayerGrapObject?.Invoke(this, EventArgs.Empty);
        }
    }
}
