using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AgentMover : MonoBehaviour
{
    public float moveSpeed = 3f;
    private List<Cell> path;

    // Appelé par Pathfinder quand un chemin est trouvé
    public void SetPath(List<Cell> newPath)
    {
        path = newPath;
        StopAllCoroutines();

        if (path != null && path.Count > 0)
        {
            StartCoroutine(FollowPath());
        }
    }

    IEnumerator FollowPath()
    {
        foreach (Cell step in path)
        {
            Vector3 targetPos = step.transform.position;
            targetPos.z = transform.position.z; // garder le même Z (2D/3D)

            while (Vector3.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPos,
                    moveSpeed * Time.deltaTime
                );
                yield return null;
            }
        }
    }
}
