using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;

    private bool hasBeenPickedUp = false;

    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }

    const string playerString = "Player";
    private void OnTriggerEnter(Collider other)
    {
        // LOG #1: Announce that the function was called and what hit it.
        Debug.Log("--- OnTriggerEnter fired on: " + gameObject.name + " by " + other.name + " ---");

        // LOG #2: Report the status of our flag BEFORE we check it.
        Debug.Log("Current status of 'hasBeenPickedUp': " + hasBeenPickedUp);

        if (hasBeenPickedUp)
        {
            // LOG #3: Tell us if the gate worked.
            Debug.Log("Gate is already closed. Exiting.");
            return;

        }

        if (other.gameObject.CompareTag(playerString))
        {
            // LOG #4: Tell us we are processing the pickup.
            Debug.Log("GATE IS OPEN! Processing pickup and closing gate.");
            
            hasBeenPickedUp = true;
            OnPickup();
            Destroy(gameObject);
        }
    }

    protected abstract void OnPickup();
}