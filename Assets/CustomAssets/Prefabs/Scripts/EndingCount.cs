using UnityEngine;

public class EndingCount : MonoBehaviour
{

    int playerEnds = 0;
    bool hasEntered;


    

    public void PlayerEndEncounter()
    {
        playerEnds++;
        hasEntered = true;

        Debug.Log(playerEnds);

    }
}
