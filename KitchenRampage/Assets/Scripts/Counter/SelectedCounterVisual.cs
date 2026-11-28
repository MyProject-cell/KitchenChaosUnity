using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectedCounterVisual : MonoBehaviour
{
    // Counter auquel ce visuel est associé.
    [SerializeField] private BaseCounter basecounter;

    // Objet visuel à afficher lorsque le Counter est sélectionné.
    [SerializeField] private GameObject[] visualGameObjectArray;

    private void Start()
    {
        // On s'abonne à l'event pour détecter quand le Counter sélectionné change.
        Player.Instance.OnSelectedCounterChanged += Player_OnSelectedCounterChanged;
    }

    private void Player_OnSelectedCounterChanged(object sender, Player.OnSelectedCounterChangedEventArgs e)
    {
        // Si ce Counter est celui sélectionné par le joueur, on affiche le visuel.
        if (e.selectedCounter == basecounter)
        {
            Show();
        }
        else
        {
            // Sinon, on cache le visuel.
            Hide();
        }
    }

    private void Hide()
    {
        foreach (GameObject visualGameObject in visualGameObjectArray)
        {
            // Désactive le GameObject visuel.
            visualGameObject.SetActive(false);
        }
    }

    private void Show()
    {
        foreach (GameObject visualGameObject in visualGameObjectArray)
        {
            // Active le GameObject visuel.
            visualGameObject.SetActive(true);
        }
    }
}