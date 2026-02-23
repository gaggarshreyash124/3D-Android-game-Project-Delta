using UnityEngine;

public class Rock : MonoBehaviour
{
    public void Destroyself()
    {
        Destroy(gameObject,.2f);
    }
}
