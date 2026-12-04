using UnityEngine;

public class MoveObject : MonoBehaviour
{
    [Header("-------------- Changeble Values")]
    [SerializeField] private float startMoveSpeed = 1.0f;
    [SerializeField] private float moveSpeed = 1.0f;
    [SerializeField] private Vector3[] positions;
    [SerializeField] private float allowedOffset;

    [Header("-------------- Background Values (do not change)")]
    public bool isMoving = false;
    public int pos;
    [SerializeField] private Vector3 currentPos;
    public Vector3 targetPos;

    private void Update()
    {
        if (isMoving) 
        { 
            currentPos = transform.position;

            var step = moveSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(currentPos, targetPos, step);

            if(currentPos.x > targetPos.x - allowedOffset && currentPos.y > targetPos.y - allowedOffset
                && currentPos.x < targetPos.x + allowedOffset && currentPos.y < targetPos.y + allowedOffset) 
            { 
                isMoving = false;
                moveSpeed = startMoveSpeed;
            }
        }
    }

    public void MoveTo(int newPos)
    {
        pos = newPos;
        targetPos = positions[pos];
        isMoving = true;
    }

    public void MoveTo(int newPos, float tempMoveSpeed)
    {
        moveSpeed = tempMoveSpeed;
        MoveTo(newPos);
    }
}
