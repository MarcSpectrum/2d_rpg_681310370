using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class AreaExit : MonoBehaviour
{
    [SerializeField]
    private GameObject spawnPoint;
    public GameObject SPAWNPOINT { get { return spawnPoint; } }

    [SerializeField]
    private string newScene;

    [SerializeField]
    private int enterPointID;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(newScene);
            Settings.enterPointID = enterPointID;
            Settings.isWarping = true;
        }
    }
}
