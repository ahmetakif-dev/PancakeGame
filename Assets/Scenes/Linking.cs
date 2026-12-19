using UnityEngine;

public class Linking : MonoBehaviour
{
    private bool isCaught = false;
    private BasketMovement basket;
    private Rigidbody rb;
    private Collider col;
    private Renderer rend;

    [SerializeField] private float catchRadius = 2.0f;    // Catch radius (top pancake to falling pancake)
    [SerializeField] private float maxTotalRadius = 2.6f; // Total catch radius (basket center to pancake center)

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rend = GetComponentInChildren<Renderer>();
        basket = FindObjectOfType<BasketMovement>();
        // Ensure that the basket is found in the scene
    }

    private void FixedUpdate()
    {
        if (isCaught || basket == null || rb == null) return;

        if (rb.velocity.y >= -0.1f) return;

        Vector3 myCenter = rend != null ? rend.bounds.center : transform.position;
        float targetY = basket.GetNextY();
        // I took the code from AI and modified it a bit. The original code had a very small range for catching pancakes, which made it difficult to catch fast-falling pancakes. I expanded the lower limit to make it easier to catch them.

        // Check if the pancake is within the catchable range of the basket
        if (myCenter.y <= targetY + 0.25f && myCenter.y >= targetY - 1.2f)
        {
            Vector3 topCenter = basket.GetTopCenter();
            Vector3 basketCenter = basket.GetBasketCenter();

            float distToTop = Vector2.Distance(
                new Vector2(myCenter.x, myCenter.z),
                new Vector2(topCenter.x, topCenter.z)
            );

            float distToBasket = Vector2.Distance(
                new Vector2(myCenter.x, myCenter.z),
                new Vector2(basketCenter.x, basketCenter.z)
            );

            if (distToTop <= catchRadius && distToBasket <= maxTotalRadius)
            {
                CatchPancake(targetY, myCenter);
            }
        }
    }

    private void CatchPancake(float targetY, Vector3 myCenter)
    {
        isCaught = true;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        if (col != null) col.enabled = false;

        transform.SetParent(basket.transform);

        float yDiff = targetY - myCenter.y;
        transform.position += new Vector3(0f, yDiff, 0f);
        transform.rotation = Quaternion.Euler(-90f, 0f, 0f);

        basket.AddToStack(transform);
    }
}
// In somewhere in the code, I took the code from AI and modified it a bit.
// Main problem about the linking code is that it was very hard to catch pancakes because the range for catching them was too small. 
// Also some physical issues were there, like the pancake would bounce off the basket and fall down. I fixed some of these issues but I think there are still some issues with the physics. I will try to fix them in the next update.