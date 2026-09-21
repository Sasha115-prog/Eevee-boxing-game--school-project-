using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class FightManager : MonoBehaviour
{
    public Health playerHealth;
    public Health enemyHealth;

    public PlayerCombat playerCombat;
    public EnemyCombat enemyCombat;

    public GameObject koText;
    public GameObject restartButton;

    private bool fightOver = false;

    void Update()
    {
        if (fightOver)
        {
            return;
        }

        if (enemyHealth != null && enemyHealth.isDefeated)
        {
            EndFight("YOU WIN!");
        }
        else if (playerHealth != null && playerHealth.isDefeated)
        {
            EndFight("YOU LOSE!");
        }
    }

    void EndFight(string result)
    {
        fightOver = true;

        Debug.Log(result);

        // Stop combat
        if (playerCombat != null)
        {
            playerCombat.CancelInvoke();
            playerCombat.enabled = false;
        }

        if (enemyCombat != null)
        {
            enemyCombat.CancelInvoke();
            enemyCombat.enabled = false;
        }

        // Show result
        if (koText != null)
        {
            koText.SetActive(true);

            TMP_Text text = koText.GetComponent<TMP_Text>();

            if (text != null)
            {
                text.text = result;
            }
        }

        // Show restart button
        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }

    public void RestartFight()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
