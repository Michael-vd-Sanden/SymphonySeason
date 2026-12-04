using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CandlePuzzelManager : MonoBehaviour
{
    [Header("-------------- Required Objects")]
    [SerializeField] private GameObject doorObject;
    [SerializeField] private VictoryTrigger victoryTrigger;
    [SerializeField] private MetronomeScript metronome;

    [Header("-------------- Changeble Values")]
    public float timeDifferenceAllowance;  //hoeveel marge je hebt voor het klikken van de knoppen
                                           // set in cp initiator, initialise classes
    [SerializeField] private float waitTimeAfterFinish; //hoeveel tijd zit tussen het aanlopen vd player naar het dichtgaan van het doek

    [Header("-------------- Background Values (do not change)")]
    public bool firstCandleOn;
    public CandleScript[] candles;

    public void ResetLevel() //called by reset btn in scene & on fail
    {
        foreach(CandleScript c in candles) 
        {
            c.ResetCandle();
            firstCandleOn = false;
        }
    }

    public void CandleTurnedOn(CandleScript can)
    {
        if (!firstCandleOn) 
        {
            firstCandleOn = true;
            can.isFirstCandle = true;
        }
    }

    public IEnumerator CheckIfCandlesOut()
    {
        foreach (CandleScript c in candles) 
        {
            if (!c.isFirstCandle)
            {
                c.allowedTimer = false;     //stopt de timeAfterExtinguish timer
                if (!c.hasBeenOn)      //has every candle been on before?
                {
                    Debug.Log("nog niet aan geweest"); //----> feedback naar players
                    ResetLevel();
                    break;
                }

                if(c.timeAfterExtinguish == 0f)
                {
                    c.allowedTimer = true;
                    yield return new WaitForSecondsRealtime(timeDifferenceAllowance);
                    c.allowedTimer = false;
                    if (c.timeAfterExtinguish == 0f)
                    {
                        Debug.Log("nog niet uit");
                        ResetLevel();
                        break;
                    }
                }

                if (c.timeAfterExtinguish > timeDifferenceAllowance)     //are they out at the same time?
                {
                    Debug.Log("te lang geleden");   //----> feedback naar players
                    ResetLevel();
                    break;
                }
                //all candles are out at the same time and have been on before
                Debug.Log("success");
                doorObject.SetActive(false);
                StartCoroutine(victoryTrigger.Victory(waitTimeAfterFinish));
                metronome.metronomeIsActive = false;
                break;
            }
        }
    }
}
