using UnityEngine;
using System.Collections;

public class PlayerDodge : MonoBehaviour
{
    public bool dodgeWindowOpen = false;

    public bool perfectDodge = false;
    public bool failedDodge = false;
    public bool normalDodge = false;

    public CombatFeedback combatFeedback;

    private Vector3 normalPosition;

    [Header("Normal Dodge")]
    public float dodgeDistance = 1.5f;
    public float dodgeDuration = 0.25f;

    private bool isDodging = false;

    void Start()
    {
        normalPosition = transform.position;
    }

    void Update()
    {
        // Dodge LEFT
        if (Input.GetKeyDown(KeyCode.A))
        {
            AttemptNormalDodge(-1);
        }

        // Dodge RIGHT
        if (Input.GetKeyDown(KeyCode.D))
        {
            AttemptNormalDodge(1);
        }

        // Perfect Dodge
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AttemptPerfectDodge();
        }
    }

    void AttemptNormalDodge(int direction)
    {
        if (!dodgeWindowOpen || isDodging)
        {
            return;
        }

        normalDodge = true;
        dodgeWindowOpen = false;
        isDodging = true;

        Debug.Log("NORMAL DODGE!");

        if (combatFeedback != null)
        {
            combatFeedback.ShowFeedback("DODGE!");
        }

        StartCoroutine(DodgeMovement(direction));
    }

    IEnumerator DodgeMovement(int direction)
    {
        Vector3 startPosition = transform.position;

        Vector3 dodgePosition = new Vector3(
            normalPosition.x + (dodgeDistance * direction),
            normalPosition.y,
            normalPosition.z
        );

        float timer = 0f;

        // Move to the side
        while (timer < dodgeDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / dodgeDuration;

            transform.position = Vector3.Lerp(
                startPosition,
                dodgePosition,
                progress
            );

            yield return null;
        }

        transform.position = dodgePosition;

        // Stay to the side briefly
        yield return new WaitForSeconds(0.15f);

        timer = 0f;

        // Return to center
        while (timer < dodgeDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / dodgeDuration;

            transform.position = Vector3.Lerp(
                dodgePosition,
                normalPosition,
                progress
            );

            yield return null;
        }

        transform.position = normalPosition;

        normalDodge = false;
        isDodging = false;

        Debug.Log("DODGE FINISHED.");
    }

    void AttemptPerfectDodge()
    {
        if (dodgeWindowOpen)
        {
            perfectDodge = true;
            failedDodge = false;

            dodgeWindowOpen = false;

            Debug.Log("PERFECT DODGE! NEXT ATTACK DOES 2X DAMAGE!");

            if (combatFeedback != null)
            {
                combatFeedback.ShowFeedback("PERFECT!");
            }

            Invoke(nameof(ResetPerfectDodge), 5f);
        }
        else
        {
            perfectDodge = false;
            failedDodge = true;

            Debug.Log("FAILED DODGE! NEXT HIT DOES 2X DAMAGE!");

            if (combatFeedback != null)
            {
                combatFeedback.ShowFeedback("FAILED!");
            }

            Invoke(nameof(ResetFailedDodge), 1f);
        }
    }

    void ResetPerfectDodge()
    {
        perfectDodge = false;

        Debug.Log("PERFECT DODGE BONUS EXPIRED.");
    }

    void ResetFailedDodge()
    {
        failedDodge = false;
    }

    public void OpenDodgeWindow()
    {
        dodgeWindowOpen = true;

        perfectDodge = false;
        failedDodge = false;
        normalDodge = false;

        Debug.Log("DODGE WINDOW OPEN!");

        Invoke(nameof(CloseDodgeWindow), 0.3f);
    }

    void CloseDodgeWindow()
    {
        dodgeWindowOpen = false;
    }

    public bool UsePerfectDodgeBonus()
    {
        if (perfectDodge)
        {
            perfectDodge = false;

            Debug.Log("2X DAMAGE BONUS USED!");

            if (combatFeedback != null)
            {
                combatFeedback.ShowFeedback("2X DAMAGE!");
            }

            return true;
        }

        return false;
    }
}