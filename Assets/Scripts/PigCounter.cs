using UnityEngine;

public class PigCounter : MonoBehaviour
{
    public int pigCount = 0;

    void Update()
    {
        pigCount = GameObject.FindGameObjectsWithTag("Pig").Length;

        if (pigCount <= 0)
        {
            Debug.Log("All pigs are destroyed!");
        }
    }
}
