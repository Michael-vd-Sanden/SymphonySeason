using UnityEngine;

public class PlayerEnter : MonoBehaviour
{
    [SerializeField] private MoveObject movePlayer;
    [SerializeField] private PlayerData playerData;
    [SerializeField] private MetronomeScript metronome;

    private bool isMoving = false;

    private void Update()
    {
        if (isMoving) 
        { 
            playerData.currentPos = movePlayer.transform.position; //playersprites follow
        }
        if(movePlayer.transform.position == movePlayer.targetPos) 
        { 
            isMoving = false;
            metronome.metronomeIsActive = true;
        }
    }

    public void MovePlayer(int pos)
    {
        isMoving = true;
        metronome.metronomeIsActive = false;

        movePlayer.MoveTo(pos);
        playerData.isMoving = true;
        playerData.destination = movePlayer.targetPos;
    }
}
