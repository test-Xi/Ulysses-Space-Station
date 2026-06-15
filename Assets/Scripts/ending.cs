using UnityEngine;
using UnityEngine.SceneManagement;

public class ending : MonoBehaviour, InteractionHandler
{
    [SerializeField] private GameObject Player;

    private void OnCollisionEnter(Collision collision)
    {
        // collision.gameObject 是撞到这个物体的对象
        if (collision.gameObject.CompareTag("Player"))
        {
            LoadMenuScene();
        }
    }

    private void OnTriggerEnter(Collider coll)
    {
        // coll 是进入触发器的对象
        if (coll.CompareTag("Player"))
        {
            LoadMenuScene();
        }
    }

    public void Activate()
    {
        LoadMenuScene();
    }

    public void Read()
    {
    }

    private void LoadMenuScene()
    {
        SceneManager.LoadScene("menu");
    }
}