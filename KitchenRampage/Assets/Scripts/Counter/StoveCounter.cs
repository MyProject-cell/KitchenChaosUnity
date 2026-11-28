using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static CuttingCounter;

public class StoveCounter : BaseCounter,IHasProgress
{
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public State state;
    }

    public enum State
    {
        Idle,
        Frying,
        Fried,
        Burned,
    }

    [SerializeField] private FryingRecepieSO[] fryingRecepieSOs;
    [SerializeField] private BurningRecepieSO[] burningRecepieSOs;

    private State state;
    private float fryingTimer;
    private FryingRecepieSO fryingRecepieSO;
    private float burningTimer;
    private BurningRecepieSO burningRecepieSO;


    public void Start()
    {
        state = State.Idle; 
    }
    private void Update()
    {
        if (HasKitchenObject())
        {
            switch (state)
            {
                case State.Idle:
                    break;
                case State.Frying:
                    fryingTimer += Time.deltaTime;

                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        progress = fryingTimer / fryingRecepieSO.fryingTimeMax
                    });

                    if (fryingTimer > fryingRecepieSO.fryingTimeMax)
                    {
                        // Fried
                        GetKitchenObject().DestroySelf();
                        KitchenObject.SpawnKitchenObject(fryingRecepieSO.output, this);
                        state = State.Fried;
                        burningTimer = 0f;
                        burningRecepieSO = GetBurningRecepieSOInput(GetKitchenObject().GetkitchenObject());

                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });
                        Debug.Log("Object fried");
                    }

                    break;
                case State.Fried:
                    burningTimer += Time.deltaTime;

                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        progress = burningTimer / burningRecepieSO.burningTimerMax
                    });

                    if (burningTimer > burningRecepieSO.burningTimerMax)
                    {
                        // Fried
                        GetKitchenObject().DestroySelf();
                        KitchenObject.SpawnKitchenObject(burningRecepieSO.output, this);
                        state = State.Burned;
                        burningTimer = 0f;

                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });
                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                        {
                            progress = 0f
                        });
                    }
                    break;
                case State.Burned:
                    break;

            }
        }
    }

    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        {
            //Il y a pas de object sur le couter
            if (player.HasKitchenObject())
            {
                if (HasRecepiWithInput(player.GetKitchenObject().GetkitchenObject()))
                {
                    // le joueur a qlq qui peut etre frie dans les mains et ducoup on le pose
                    player.GetKitchenObject().SetKitchenObjectParents(this);
                    fryingRecepieSO = GetFryingRecepieSOInput(GetKitchenObject().GetkitchenObject());
                    state = State.Frying;
                    fryingTimer = 0f;

                    OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                    {
                        state = state
                    });
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        progress = fryingTimer / fryingRecepieSO.fryingTimeMax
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
                        state = State.Idle;
                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });
                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                        {
                            progress = 0f
                        });
                    }
                }
            }
            else
            {
                // le joueur n'a rien donc on fait rien
                // donc on lui donne se qu'il y a sur le counter
                GetKitchenObject().SetKitchenObjectParents(player);
                state = State.Idle;
                OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                {
                    state = state
                });
                OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                {
                    progress = 0f
                });  
            }
        }
    }
    private bool HasRecepiWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        FryingRecepieSO recepieSO = GetFryingRecepieSOInput(inputKitchenObjectSO);
        return recepieSO != null;
    }

    private KitchenObjectSO GetOutputForInput(KitchenObjectSO kitchenObjectSO)
    {
        FryingRecepieSO recepieSO = GetFryingRecepieSOInput(kitchenObjectSO);
        if (recepieSO != null)
        {
            return recepieSO.output;
        }
        else
        {
            return null;
        }
    }
    private FryingRecepieSO GetFryingRecepieSOInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (FryingRecepieSO recepieSO in fryingRecepieSOs)
        {
            if (recepieSO.input == inputKitchenObjectSO)
            {
                return recepieSO;
            }
        }
        return null;
    }
    private BurningRecepieSO GetBurningRecepieSOInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (BurningRecepieSO recepieSO in burningRecepieSOs)
        {
            if (recepieSO.input == inputKitchenObjectSO)
            {
                return recepieSO;
            }
        }
        return null;
    }
}
