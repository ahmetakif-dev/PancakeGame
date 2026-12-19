using UnityEngine;

public class PlaneControl : MonoBehaviour
{
    public PancakeSpawner spawner; 

    public void Start()
    {
        spawner = FindFirstObjectByType<PancakeSpawner>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pancake"))
        {
            spawner.DecreaseScore();
            collision.gameObject.tag = "Untagged";
            // There are some bugs when I didn't destroy the pancake, so I just changed its tag to "Untagged" instead of destroying it.
        }
    }
}