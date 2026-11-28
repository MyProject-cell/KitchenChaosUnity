using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenObject : MonoBehaviour
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    private IKitchenObjectParents kitchenObjectParents;
    public KitchenObjectSO GetkitchenObject()
    {
        return kitchenObjectSO;
    }
    public void SetKitchenObjectParents(IKitchenObjectParents kitchenObjectParents)
    {
        // Si l'objet était déjà sur un autre comptoir,
        // on retire l'objet de cet ancien comptoir.
        if (this.kitchenObjectParents != null)
        {
            this.kitchenObjectParents.ClearKitchenObject();
        }

        // On enregistre le nouveau comptoir dans le KitchenObject.
        this.kitchenObjectParents = kitchenObjectParents;

        if (kitchenObjectParents.HasKitchenObject())
        {
            Debug.LogError("IKitchenObjectParents a deja un KitchenObject");
        }
        // On indique au nouveau comptoir qu'il possède maintenant cet objet.
        kitchenObjectParents.SetKitchenObject(this);

        // Change le parent de l'objet pour qu'il suive le nouveau comptoir.
        transform.parent = kitchenObjectParents.GetKitchenObjectFollowTransform();

        // Replace l'objet au centre du point de placement du nouveau comptoir.
        transform.localPosition = Vector3.zero;
    }
    public IKitchenObjectParents GetKitchenObjectParent()
    {
        return this.kitchenObjectParents;
    }
    //On se débarrasse de l'objet dans certains cas, comme dans le cas où on le découpe.
    public void DestroySelf()
    {
        kitchenObjectParents.ClearKitchenObject();
        Destroy(gameObject);
    }

    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject)
    {
        if(this is PlateKitchenObject)
        {
            plateKitchenObject = this as PlateKitchenObject;
            return true;
        }
        else
        {
            plateKitchenObject = null;
            return false;
        }

    }

    public static KitchenObject SpawnKitchenObject(KitchenObjectSO kitchenObjectSO, IKitchenObjectParents kitchenObjectParent)
    {
        Transform kitchenObjectTransform = Instantiate(kitchenObjectSO.prefab);
        KitchenObject kitchenObject = kitchenObjectTransform.GetComponent<KitchenObject>();

        kitchenObject.SetKitchenObjectParents(kitchenObjectParent);

        return kitchenObject;
    }
}
