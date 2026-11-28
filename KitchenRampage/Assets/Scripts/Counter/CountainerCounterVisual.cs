using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class CountainerCounterVisual : MonoBehaviour
{
    private Animator _animator;
    private const string OPEN_CLOSE = "OpenClose";
    [SerializeField] private CountainerCounter containerCounter;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        containerCounter.OnPlayerGrapObject += ContainerCounter_OnPlayerGrapObject;
    }

    private void ContainerCounter_OnPlayerGrapObject(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(OPEN_CLOSE);
    }
}
