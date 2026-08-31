using UnityEngine;

public class PlayerParametrs : MonoBehaviour
{
    public static PlayerParametrs Instance { get; private set; }
    [HideInInspector]public GameObject player;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); 
            return;
        }

        Instance = this; 
        DontDestroyOnLoad(gameObject);
    }
}
