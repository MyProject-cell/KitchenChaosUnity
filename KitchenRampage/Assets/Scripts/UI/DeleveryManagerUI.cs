using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleveryManagerUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private Transform recipeTemplate;

    private void Awake()
    {
        recipeTemplate.gameObject.SetActive(false);
    }

    public void Start()
    {
        DeleveryManager.Instance.OnRecepieSpawned += Delevery_OnRecepieSpawned;
        DeleveryManager.Instance.OnRecepieCompleted += Delevery_OnRecepieCompleted;
        UpdateVisual();
    }
    private void Delevery_OnRecepieSpawned(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    private void Delevery_OnRecepieCompleted(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }
    private void UpdateVisual()
    {
        foreach(Transform child in container)
        {
            if (child == recipeTemplate) continue;
            Destroy(child.gameObject);
        }

        foreach (RecepeSO recepeSO in DeleveryManager.Instance.GetWaitingRecipeSOList())
        {
            Transform recipeTransform = Instantiate(recipeTemplate, container);
            recipeTransform.gameObject.SetActive(true);
            recipeTransform.GetComponent<DeleveryManagerSingleUI>().SetRecepeSO(recepeSO);
        }
    }

}
