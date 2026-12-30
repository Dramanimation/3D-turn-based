using UnityEngine;

public class EncounterTrigger : MonoBehaviour
{
    public GameObject exploringCamera;
    public GameObject battleCamera;
    bool fighting;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !fighting)
        {
            Debug.Log("Player encountered an enemy");
            fighting = true;
            exploringCamera.SetActive(false);
            battleCamera.SetActive(true);
            Debug.Log("Now fight :D");
        }
    }
}
