using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IKitchenObjectParents
{
    public Transform GetKitchenObjectFollowTransform();

    public KitchenObject GetKitchenObject();
    public void SetKitchenObject(KitchenObject kitchenObject);

    public void ClearKitchenObject();
    public bool HasKitchenObject();
}
