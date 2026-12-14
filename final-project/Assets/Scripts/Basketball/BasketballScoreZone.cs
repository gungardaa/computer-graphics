using UnityEngine;

public sealed class BasketballScoreZone : MonoBehaviour
{
    [SerializeField] private BasketballCourtGame courtGame;
    [SerializeField] private string basketName = "A";

    public void Configure(BasketballCourtGame game, string side)
    {
        courtGame = game;
        basketName = side;
    }

    private void OnTriggerEnter(Collider other)
    {
        BasketballBallInteractable ball = other.GetComponentInParent<BasketballBallInteractable>();
        if (ball == null || courtGame == null)
            return;

        Rigidbody body = ball.GetComponent<Rigidbody>();
        if (body != null && body.linearVelocity.y < -0.15f && ball.TryMarkScored())
            courtGame.AwardPointForBasket(basketName);
    }
}
