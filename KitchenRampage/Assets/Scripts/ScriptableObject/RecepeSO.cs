using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class RecepeSO : ScriptableObject
{
    public List<KitchenObjectSO> kitchenObjectSOs;

    public string recepeName;
}
