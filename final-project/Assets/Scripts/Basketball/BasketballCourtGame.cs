using UnityEngine;

public sealed class BasketballCourtGame : MonoBehaviour
{
    [SerializeField] private TextMesh scoreDisplay;
    [SerializeField] private int scoreA;
    [SerializeField] private int scoreB;

    private bool playerInside;

    public void Configure(TextMesh display)
    {
        scoreDisplay = display;
        ResetScore();
    }

    public void AwardPointForBasket(string basketName)
    {
        // A basket on side A awards the opposing side B, and vice versa.
        if (basketName == "A")
            scoreB++;
        else if (basketName == "B")
            scoreA++;

        UpdateDisplay();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<FirstPersonController>() == null)
            return;

        playerInside = true;
        UpdateDisplay();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!playerInside || other.GetComponentInParent<FirstPersonController>() == null)
            return;

        playerInside = false;
        ResetScore();
    }

    private void ResetScore()
    {
        scoreA = 0;
        scoreB = 0;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (scoreDisplay != null)
            scoreDisplay.text = "A   " + scoreA + "   :   " + scoreB + "   B";
    }
}
