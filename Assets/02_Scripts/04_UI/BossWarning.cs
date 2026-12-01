using UnityEngine;
using UnityEngine.SceneManagement;

public class BossWarning : MonoBehaviour
{
    [SerializeField] private BossEnterUI ui;
    public void OnYes()
    {
        SceneManager.LoadScene(ui.selected.sceneName);
    }

    public void OnNo()
    {
        gameObject.SetActive(false);
    }
}