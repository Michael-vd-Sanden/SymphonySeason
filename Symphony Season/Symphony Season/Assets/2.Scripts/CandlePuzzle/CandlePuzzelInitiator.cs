using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class CandlePuzzelInitiator : MonoBehaviour
{
    [Header("-------------- Classes")]
    [SerializeField] private TriggerSetter curtainTransition;
    [SerializeField] private Camera cam;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private PlayerSettings playerSettings;
    [SerializeField] private PlayerFollower playerSprites;
    [SerializeField] private PlayerEnter playerEnter;

    [SerializeField] private MetronomeScript metronome;
    [SerializeField] private CandlePuzzelManager manager;

    [Header("-------------- Objects")]
    [SerializeField] private string environmentSceneName;
    [SerializeField] private Sprite[] noteValueSprites;

    [Header("-------------- Objects (do not assign)")]
    [SerializeField] private List<SpriteRenderer> noteValueSpriteRenderers;
    [SerializeField] private CandleScript[] candles;

    [Header("-------------- Scriptable Objects")]
    [SerializeField] private LevelHolder levelHolder;

    private async void Start()
    {
        await InitializeClasses();
        await CreateObjects();
        await PrepareLevel();

        levelHolder.newSceneHasLoaded = true;
        curtainTransition.SetTrigger();

        playerEnter.MovePlayer(1);
    }

    private async Task InitializeClasses() //every start and awake function that has to do with setting things
    {
        //reset player sprite
        playerSprites.ToggleLeft(0f);
        playerSprites.ToggleMoving(0f);
        playerSprites.ToggleHolding(0f);

        agent.speed = playerSettings.moveSpeed;

        //set timeDifferenceAllowance according to bpm
        switch(metronome.bpm)
        {
            case >= 120:
                manager.timeDifferenceAllowance = 0.08f; break;
            case >= 90:
                manager.timeDifferenceAllowance = 0.09f; break;
            case >= 60:
                manager.timeDifferenceAllowance = 0.10f; break;
            case < 60:
                manager.timeDifferenceAllowance = 0.11f; break;
        }

        //find every candle and assign metronome & manager
        candles = FindObjectsByType<CandleScript>(FindObjectsSortMode.None);
        for(int i = 0; i < candles.Length; i++)
        {
            candles[i].puzzelManager = manager;
            candles[i].metronome = metronome;
            noteValueSpriteRenderers.Add(candles[i].noteValueSpriteRenderer);

            
            NoteTypes n = candles[i].noteType;
            
            Sprite spr;
            foreach (Sprite sp in noteValueSprites)
            {
                if (sp.name == n.ToString())
                {
                    spr = sp;
                    noteValueSpriteRenderers[i].sprite = spr;
                }
            }
        }
        manager.candles = candles;


        await Task.Yield();
    }

    private async Task CreateObjects() //making the big objects, loading extra scenes
    {
        if(environmentSceneName != string.Empty && environmentSceneName != null) 
            SceneManager.LoadScene(environmentSceneName, LoadSceneMode.Additive);
        await Task.Yield();
    }

    private async Task PrepareLevel() //every start and awake function that has to do with posistioning and appearance
    {


        await Awaitable.WaitForSecondsAsync(1f);
        await Task.Yield();
    }
}
