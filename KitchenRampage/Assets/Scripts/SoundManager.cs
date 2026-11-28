using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private const string PLAYER_PREFS_SOUND_EFFECTS_VOLUME = "SoundEffectsVolume";
    public static SoundManager Instance {  get; private set; }
    [SerializeField] private AudioClipsRefSO audioClipsRefSO;

    private void Start()
    {
        DeleveryManager.Instance.OnRecepieSucces += DeleveryManage_OnRecepieSucces;
        DeleveryManager.Instance.OnRecepieFailed += DeleveryManage_OnRecepieFailed;
        CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;
        Player.Instance.OnPickedSomething += Player_OnPickedSomething;
        BaseCounter.OnAnyObjectPlacedHere += BaseCounter_OnAnyObjectPlacedHere;
        TrashCounter.OnAnyObjectTrashed += TrashCounter_OnAnyObjectTrashed;
    }

    private float Volume = 1f;
    public void Awake()
    {
        Instance = this;
        Volume = PlayerPrefs.GetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME,1f);

    }
    private void TrashCounter_OnAnyObjectTrashed(object sender, System.EventArgs e)
    {
        TrashCounter trashCounter = sender as TrashCounter;
        PlaySound(audioClipsRefSO.trash, trashCounter.transform.position);
    }

    private void BaseCounter_OnAnyObjectPlacedHere(object sender, System.EventArgs e)
    {
        BaseCounter baseCounter = sender as BaseCounter;
        PlaySound(audioClipsRefSO.objectDrop, baseCounter.transform.position);
    }

    private void Player_OnPickedSomething(object sender, System.EventArgs e)
    {
        PlaySound(audioClipsRefSO.chop, Player.Instance.transform.position);
    }

    private void CuttingCounter_OnAnyCut(object sender, System.EventArgs e)
    {
        CuttingCounter cuttingCounter = sender as CuttingCounter;
        PlaySound(audioClipsRefSO.chop, cuttingCounter.transform.position);
    }

    private void DeleveryManage_OnRecepieSucces(object sender, System.EventArgs e)
    {
        DeleveryCounter deleveryCounter = DeleveryCounter.Instance;
        PlaySound(audioClipsRefSO.deliverySuccess, deleveryCounter.transform.position);
    }

    private void DeleveryManage_OnRecepieFailed(object sender, System.EventArgs e)
    {
        DeleveryCounter deleveryCounter = DeleveryCounter.Instance; 
        PlaySound(audioClipsRefSO.deliveryFail, deleveryCounter.transform.position);
    }

    private void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volume = 1f)
    {
        PlaySound(audioClipArray[Random.Range(0, audioClipArray.Length)], position, volume);
    }
    private void PlaySound(AudioClip audioClip, Vector3 position, float volumeMultiplier = 1f)
    {
        AudioSource.PlayClipAtPoint(audioClip, position, volumeMultiplier * Volume);
    }
    public void PlayFootstepsSound(Vector3 position, float volume)
    {
        PlaySound(audioClipsRefSO.footstep, position, volume);
    }

    public void ChangeVolume()
    {
        Volume += .1f;
        if(Volume > 1f)
        {
            Volume = 0f;
        }
        PlayerPrefs.SetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, Volume);
        PlayerPrefs.Save();
    }
    public float GetVolume()
    {
        return Volume;
    }
}