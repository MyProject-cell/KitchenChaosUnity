using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounter : BaseCounter, IHasProgress
{
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;
    public event EventHandler OnCut;
    public static event EventHandler OnAnyCut;
    new public static void ResetStaticData()
    {
        OnAnyCut = null;
    }


    [SerializeField] private CuttingRecepieSO[] cuttingRecepieSOArray;
    private int CuttingProgess;
    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        {
            //Il y a pas de object sur le couter
            if (player.HasKitchenObject())
            {
                if(HasRecepiWithInput(player.GetKitchenObject().GetkitchenObject()))
                {
                    // le joueur a qlq dans les mains et ducoup on le pose
                    player.GetKitchenObject().SetKitchenObjectParents(this);
                    CuttingProgess = 0;
                    CuttingRecepieSO cuttingRecepieSO = GetCuttingRecepieSOInput(GetKitchenObject().GetkitchenObject());
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        progress = (float)CuttingProgess / cuttingRecepieSO.cuttingProgressMax,

                    });
                }
            }
            else
            {
                // le joueur n'a rien donc on fait rien
            }
        }
        else
        {
            // il y a qlq sur le counter
            if (player.HasKitchenObject())
            {
                // le joueur a qlq dans les main
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject1))
                {
                    // le joueur a une assiete
                    PlateKitchenObject plateKitchenObject = player.GetKitchenObject() as PlateKitchenObject;
                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetkitchenObject()))
                    {
                        GetKitchenObject().DestroySelf();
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
    public override void InteractAlternate(Player player)
    {
        if (HasKitchenObject() && HasRecepiWithInput(GetKitchenObject().GetkitchenObject()))
        {
            CuttingProgess++;

            OnCut?.Invoke(this,EventArgs.Empty);
            OnAnyCut?.Invoke(this,EventArgs.Empty);

            CuttingRecepieSO cuttingRecepieSO = GetCuttingRecepieSOInput(GetKitchenObject().GetkitchenObject());
            OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
            {
                progress = (float)CuttingProgess / cuttingRecepieSO.cuttingProgressMax,

            });
            if (CuttingProgess >= cuttingRecepieSO.cuttingProgressMax)
            {
                KitchenObjectSO inputKitchenObjectSO = GetKitchenObject().GetkitchenObject();
                KitchenObjectSO outputKitchenObjectSO = GetOutputForInput(inputKitchenObjectSO);

                // Si une recette existe pour cet ingrédient
                if (outputKitchenObjectSO != null)
                {
                    GetKitchenObject().DestroySelf();
                    KitchenObject.SpawnKitchenObject(outputKitchenObjectSO, this);
                }
                else
                {
                    //Debug.LogWarning($"Aucune recette de découpe trouvée pour : {inputKitchenObjectSO.name}");
                }
            }
        }
    }

    private bool HasRecepiWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        CuttingRecepieSO cuttingRecepieSO = GetCuttingRecepieSOInput(inputKitchenObjectSO);
        return cuttingRecepieSO != null;
    }

    private KitchenObjectSO GetOutputForInput(KitchenObjectSO kitchenObjectSO)
    {
        CuttingRecepieSO cuttingRecepieSO = GetCuttingRecepieSOInput(kitchenObjectSO);
        if(cuttingRecepieSO != null)
        {
            return cuttingRecepieSO.output;
        }
        else
        {
            return null;
        }
    }
    private CuttingRecepieSO GetCuttingRecepieSOInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (CuttingRecepieSO cuttingRecepieSO in cuttingRecepieSOArray)
        {
            if (cuttingRecepieSO.input == inputKitchenObjectSO)
            {
                return cuttingRecepieSO;
            }
        }
        return null;
    }
}
