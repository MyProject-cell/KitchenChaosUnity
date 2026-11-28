using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Permet de créer un nouvel objet KitchenObjectSO directement dans Unity
[CreateAssetMenu()]
public class KitchenObjectSO : ScriptableObject
{
    // Le prefab de l'objet à créer dans la scène
    public Transform prefab;

    // L'image utilisée pour représenter l'objet dans l'interface
    public Sprite sprite;

    // Le nom de l'objet (ex : Tomato, Cheese, Bread...)
    public string objectName;
}