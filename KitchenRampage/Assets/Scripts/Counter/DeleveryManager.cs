using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleveryManager : MonoBehaviour
{
    public EventHandler OnRecepieSpawned;
    public EventHandler OnRecepieCompleted;
    public EventHandler OnRecepieSucces;
    public EventHandler OnRecepieFailed;

    public static DeleveryManager Instance { get; private set; }
    [SerializeField] private RecepeListSO recepeListSO;
    private List<RecepeSO> waitingRecipeSOList;
    private float spawnRecepeTimer;
    private float spawnRecepeTimerMax = 4f;
    private int waitingRecepeMax = 4;
    private int successFulRecepesAmouth;

    private void Awake()
    {
        Instance = this;
        waitingRecipeSOList = new List<RecepeSO>();
    }

    private void Update()
    {
        spawnRecepeTimer -= Time.deltaTime;
        if(spawnRecepeTimer <= 0f)
        {
            spawnRecepeTimer = spawnRecepeTimerMax;

            if(waitingRecipeSOList.Count < waitingRecepeMax)
            {
                RecepeSO waitingRecipeSO = recepeListSO.recepeSOList[UnityEngine.Random.Range(0, recepeListSO.recepeSOList.Count)];
                waitingRecipeSOList.Add(waitingRecipeSO);
                OnRecepieSpawned?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for (int i = 0; i < waitingRecipeSOList.Count; i++)
        {
            RecepeSO waitingRecipeSO = waitingRecipeSOList[i];

            // 1. Vérifier si l'assiette a le même nombre d'ingrédients que la recette
            if (waitingRecipeSO.kitchenObjectSOs.Count == plateKitchenObject.GetKitchenObjectSOs().Count)
            {
                bool plateContentsMatchesRecipe = true;

                // 2. Vérifier chaque ingrédient de la recette
                foreach (KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOs)
                {
                    bool ingredientFound = false;

                    // Chercher si cet ingrédient est présent sur l'assiette du joueur
                    foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOs())
                    {
                        if (plateKitchenObjectSO == recipeKitchenObjectSO)
                        {
                            // L'ingrédient correspond !
                            ingredientFound = true;
                            break;
                        }
                    }

                    if (!ingredientFound)
                    {
                        // Cet ingrédient de la recette n'a pas été trouvé sur l'assiette
                        plateContentsMatchesRecipe = false;
                        break;
                    }
                }

                if (plateContentsMatchesRecipe)
                {
                    // 3. Le joueur a livré la bonne recette 
                    successFulRecepesAmouth++;
                    waitingRecipeSOList.RemoveAt(i);
                    OnRecepieCompleted?.Invoke(this,EventArgs.Empty);
                    OnRecepieSucces?.Invoke(this,EventArgs.Empty);
                    // On arrête la méthode ici car on a trouvé la recette
                    return;
                }
            } 
        }

        // 4. Aucune correspondance trouvée après avoir vérifié toutes les recettes en attente
        OnRecepieFailed?.Invoke(this, EventArgs.Empty);
    }

    public List<RecepeSO> GetWaitingRecipeSOList()
    {
        return waitingRecipeSOList;
    }

    public int GetSuccesRecepesAmouth()
    {
        return successFulRecepesAmouth;
    }
}
