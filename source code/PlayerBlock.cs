using UnityEngine;

public class PlayerBlock : MonoBehaviour
{
    public bool isBlocking = false;

    public CombatFeedback combatFeedback;

    void Update()
    {
        if (Input.GetKey(KeyCode.S))
        {
            if (!isBlocking)
            {
                isBlocking = true;

                if (combatFeedback != null)
                {
                    combatFeedback.ShowFeedback("BLOCK!");
                }
            }
        }
        else
        {
            isBlocking = false;
        }
    }
}
