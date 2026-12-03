using UnityEngine;

public class Door : MonoBehaviour
{
    public bool locked = true;
    public void Open()
    {
        if (!locked){
            Destroy(gameObject);
        }
    }
}
