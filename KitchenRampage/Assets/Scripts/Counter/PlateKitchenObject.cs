using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObject
{

    public event EventHandler<OnIngredientAddedEventArgs> OnIngredientAdded;
    public class OnIngredientAddedEventArgs : EventArgs
    {
        public KitchenObjectSO kitchenObjectSO;
    }

    [SerializeField] private List<KitchenObjectSO> validKitchenObjectSOs;

    private List<KitchenObjectSO> kitchenObjectSOs;

    private void Awake()
    {
        kitchenObjectSOs = new List<KitchenObjectSO>();
    }
    public bool TryAddIngredient(KitchenObjectSO obj)
    {
        if (!validKitchenObjectSOs.Contains(obj))
        {
            // not valide ingredient
            return false;
        }
        if (kitchenObjectSOs.Contains(obj))
        {
            // a deja un
            return false;
        }
        else
        {
            kitchenObjectSOs.Add(obj);
            OnIngredientAdded?.Invoke(this, new OnIngredientAddedEventArgs
            {
                kitchenObjectSO = obj
            });
            return true;
        }
    }

    public  List<KitchenObjectSO> GetKitchenObjectSOs()
    {
        return kitchenObjectSOs;
    }
}
