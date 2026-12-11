using System.Collections;
using UnityEngine;

public class CandleScript : MonoBehaviour
{
    [Header("-------------- Required Objects")]
    [SerializeField] private GameObject flame;
    [SerializeField] private AudioSource flameSound;
    public GameObject igniteBtn;
    public SpriteRenderer noteValueSpriteRenderer;

    [Header("-------------- Changeble Values")]
    public NoteTypes noteType;
    
    [Header("-------------- Set in Initiator (do not change)")]
    public CandlePuzzelManager puzzelManager;
    public MetronomeScript metronome;

    [Header("-------------- Background Values (do not change)")]
    public bool isOn;
    public bool hasBeenOn, isFirstCandle, allowedTimer;
    public float timeOfNote, timeAfterExtinguish;

    private void Update()
    {
        if((hasBeenOn && !isOn) 
            && allowedTimer && !isFirstCandle)
        {
            timeAfterExtinguish += Time.deltaTime;
        }
        if(timeAfterExtinguish > 5f) { allowedTimer= false; }
    }

    public void TurnOn()    //called by ignite button in scene
    {
        isOn = true; hasBeenOn = true;
        flame.SetActive(true);
        igniteBtn.SetActive(false);
        flameSound.Play();

        metronome.CheckNoteTypeLength(this);
        puzzelManager.CandleTurnedOn(this);

        StartCoroutine(Flaming());
    }

    public IEnumerator Flaming()
    {
        yield return new WaitForSecondsRealtime(timeOfNote);
        Debug.Log("Candle is burt out in: " + timeOfNote + " seconds");
        if(isFirstCandle) 
        {
            StartCoroutine(puzzelManager.CheckIfCandlesOut());
        }
        TurnOff();
    }

    public void TurnOff() 
    {
        isOn = false;
        flame.SetActive(false);
        igniteBtn.SetActive(true);
    }

    public void ResetCandle()
    {
        isOn = false;
        flame.SetActive(false);
        hasBeenOn = false;
        timeAfterExtinguish = 0f;
        isFirstCandle = false;
        allowedTimer = true;
    }
}
