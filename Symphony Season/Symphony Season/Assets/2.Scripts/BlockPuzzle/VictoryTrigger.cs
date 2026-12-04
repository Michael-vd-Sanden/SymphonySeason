using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class VictoryTrigger : MonoBehaviour
{
    [SerializeField] private GameObject nextLevelScreen;

    [SerializeField] private TriggerSetter curtainCloser;
    [SerializeField] private MoveObject playerMover;
    [SerializeField] private NavMeshAgent playerAgent;

    [SerializeField] private PlayerData playerData;

    private bool isMoving = false;

    private void Update()
    {
        if(isMoving) 
        { 
            playerData.currentPos = playerMover.transform.position;     //so the playersprite can follow the correct position
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            StartCoroutine(Victory(0f));
        }
    }

    public IEnumerator Victory(float waitTime)
    {
        // TODO: 
        // Save the player score with JSONHandler

        isMoving = true;

        playerData.allowedToMove = false;      //so it doesn't try to calculate position on navmesh
        playerAgent.enabled = false;        //so the player can move off the navmesh
        playerMover.MoveTo(0);
        playerData.isMoving = true;
        playerData.destination = playerMover.targetPos;

        yield return new WaitForSecondsRealtime(waitTime);

        curtainCloser.SetTrigger();          //close curtain
        nextLevelScreen.SetActive(true);
    }
}
