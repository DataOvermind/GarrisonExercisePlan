using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;



public class SceneLoadFadeUI : MonoBehaviour
{   

    public static SceneLoadFadeUI Instance;
    
    public Animator animator;

    void Awake()
    {
        Instance =this;
    }

    void Start()
    {
        DontDestroyOnLoad(this);
    }

    public IEnumerator LoadScene(string gameSceneName)
    {
        animator.SetBool("FadeIn",true);
        animator.SetBool("FadeOut",false);
        yield return new WaitForSeconds(0.6f);

        AsyncOperation async = SceneManager.LoadSceneAsync(gameSceneName);
        async.completed+=OnLoadedScene;
        
    }

    public void OnLoadedScene(AsyncOperation obj)
    {
        animator.SetBool("FadeIn",false);
        animator.SetBool("FadeOut",true);
    }

    public void TickSceneChange(string sceneName)
    {
         StartCoroutine(LoadScene(sceneName));
    }
}
