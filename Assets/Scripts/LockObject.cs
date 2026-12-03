using UnityEngine;

public class LockObject : MonoBehaviour
{
    public GameObject target_door;

    public void Use()
    {
        target_door.GetComponentInParent<Door>().locked = false;
    }
}
