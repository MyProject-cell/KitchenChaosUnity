using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter 
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO; 

    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        {
            //Il y a pas de object sur le couter
            if(player.HasKitchenObject())
            {
                // le joueur a qlq dans les mains et ducoup on le pose
                player.GetKitchenObject().SetKitchenObjectParents(this);
            }
            else
            {
                // le joueur n'a rien donc on fait rien
            }
        }
        else
        {
            // il y a qlq sur le counter
            if(player.HasKitchenObject())  
            {
                // le joueur a qlq dans les main
                if(player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject1))
                {
                    // le joueur a une assiete
                    PlateKitchenObject plateKitchenObject = player.GetKitchenObject() as PlateKitchenObject;
                    if(plateKitchenObject.TryAddIngredient(GetKitchenObject().GetkitchenObject()))
                    {
                        GetKitchenObject().DestroySelf();
                    }
                }
                else
                {
                    // le joueur ne tient pas de plate mais qlq d'autre
                    if(GetKitchenObject().TryGetPlate(out plateKitchenObject1))
                    {
                        // le counter a une plate sur lui
                        if(plateKitchenObject1.TryAddIngredient(player.GetKitchenObject().GetkitchenObject()))
                        {
                            player.GetKitchenObject().DestroySelf();
                        }
                    }
                }
            }
            else
            {
                // le joueur n'a rien donc on fait rien
                // donc on lui donne se qu'il y a sur le counter
                GetKitchenObject().SetKitchenObjectParents(player);
            }
        }
    }
}

