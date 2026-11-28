using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeleveryManagerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recepeNameText;
    [SerializeField] private Transform iconContainer;
    [SerializeField] private Transform iconTemplate;

    private void Awake()
    {
        iconTemplate.gameObject.SetActive(false);
    }

    public void SetRecepeSO(RecepeSO recepeSO)
    {
        recepeNameText.text = recepeSO.recepeName;

        // 1. On nettoie d'abord les anciennes icônes
        foreach (Transform child in iconContainer)
        {
            if (child == iconTemplate) continue;
            Destroy(child.gameObject);
        } // <-- L'accolade fermante doit être ICI

        // 2. Ensuite, on génère les nouvelles icônes de la recette
        foreach (KitchenObjectSO kitchenObjectSO in recepeSO.kitchenObjectSOs)
        {
            Transform iconTransform = Instantiate(iconTemplate, iconContainer);
            iconTransform.gameObject.SetActive(true);
            iconTransform.GetComponent<Image>().sprite = kitchenObjectSO.sprite;
        }
    }

}
