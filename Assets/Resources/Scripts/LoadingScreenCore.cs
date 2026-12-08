using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

using DG.Tweening;

public class LoadingScreenCore : MonoBehaviour
{
    [SerializeField] private Image main_image;
    UnityEvent on_finish = new UnityEvent();
    Color transparent;
    Color original;

    [Header("Level States")]
    int curr_level;

    [Header("Dont Destroy On Load")]
    static LoadingScreenCore instance;

    void Awake()
    {
        DDOL();

        transparent = new Color(main_image.color.r, main_image.color.g, main_image.color.b, 0);
        original = new Color(main_image.color.r, main_image.color.g, main_image.color.b, 1);
        on_finish.AddListener(BeginFade);
        
        LoadScene("GameScene");
    }

    void DDOL()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void LoadScene(string scene)
    {
        UnityAction load_action = null;
        load_action = delegate {SceneManager.LoadScene(scene, LoadSceneMode.Single); on_finish.RemoveListener(load_action);};
        on_finish.AddListener(load_action);

        BeginAppear();
    }

    public void CompleteLevel()
    {
        int curr = PlayerPrefs.GetInt("CurrLevel");
        Debug.Log("Saved level is: "+ curr);
        Debug.Log("Attempting to save: " + (curr + 1) + " which is: " + (curr <= curr_level + 1));

        if (curr < curr_level + 1)
        {
            PlayerPrefs.SetInt("CurrLevel", curr_level + 1);
        }

        LoadScene("IntroScene");
    }

    public void LoadLevel(int index, string scene)
    {
        curr_level = index;
        LoadScene(scene);
    }

    public void BeginAppear()
    {
        main_image.DOKill(false);
        ChangeLSC(original);
    }

    public void BeginFade()
    {
        main_image.DOKill(false);
        ChangeLSC(transparent);
    }

    void ChangeLSC(Color new_color)
    {
        main_image.DOColor(new_color, 1.5f).SetUpdate(true).OnComplete(
            delegate {
                on_finish.Invoke();
            }
        );
    }
}
