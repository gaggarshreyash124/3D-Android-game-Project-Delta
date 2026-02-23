using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class cutscene : MonoBehaviour
{
    public void changescene()
    {
        SceneManager.LoadScene(2);
    }
    public void active()
    {
        this.gameObject.SetActive(false);
    }
}
