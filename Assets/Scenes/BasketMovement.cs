using System.Collections.Generic;
using UnityEngine;

public class BasketMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private Transform camTransform;
    public List<Transform> stack = new List<Transform>();
    [SerializeField] private float pancakeHeight = 0.2f; // Height of a pancake (used for calculating the next Y position)
    [SerializeField] private Collider basketCollider;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (basketCollider == null) basketCollider = GetComponent<Collider>();
    }

    private void Start()
    {
        if (camTransform == null && Camera.main != null)
            camTransform = Camera.main.transform;
    }

    private void FixedUpdate()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 movement;
        if (camTransform != null)
        {
            // For 3D movement relative to the camera's orientation
            Vector3 camForward = camTransform.forward;
            Vector3 camRight = camTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();
            movement = (camForward * verticalInput + camRight * horizontalInput).normalized * movementSpeed;
        }
        else
        {
            movement = new Vector3(horizontalInput, 0f, verticalInput).normalized * movementSpeed;
        }

        rb.velocity = new Vector3(movement.x, rb.velocity.y, movement.z);
    }

    public Vector3 GetBasketCenter()
    {
        return basketCollider != null ? basketCollider.bounds.center : transform.position;
    }

    public Vector3 GetTopCenter()
    {
        if (stack.Count == 0) return GetBasketCenter();

        Transform top = stack[stack.Count - 1];
        Renderer rend = top.GetComponentInChildren<Renderer>();
        return rend != null ? rend.bounds.center : top.position;
    }

    public float GetNextY()
    {
        if (stack.Count == 0)
        {
            return basketCollider != null
                ? basketCollider.bounds.max.y + (pancakeHeight * 0.5f)
                : transform.position.y + pancakeHeight;
        }

        Transform top = stack[stack.Count - 1];
        Renderer rend = top.GetComponentInChildren<Renderer>();
        if (rend != null)
            return rend.bounds.max.y + (pancakeHeight * 0.5f);

        return top.position.y + pancakeHeight;
    }

    public void AddToStack(Transform pancake)
    {
        stack.Add(pancake);
    }
}
// In somewhere in the code, I took the code from AI and modified it a bit. 
// Main problem about the linking code is that it was very hard to catch pancakes because the range for catching them was too small.
// Also some physical issues were there, like the pancake would bounce off the basket and fall down. I fixed some of these issues but I think there are still some issues with the physics. I will try to fix them in the next update.