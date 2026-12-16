using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;



public class SceneLoadFadeUI : MonoBehaviour
{   

    public static SceneLoadFadeUI Instance;
    
    public Animator animator;
    bool _loading;

    void Awake()
    {   
        if(Instance != null&&Instance !=this)
        {
            Destroy(gameObject);
            return;
        }
        Instance =this;
    }

    void Start()
    {
        DontDestroyOnLoad(this);
    }

    public IEnumerator LoadScene(string gameSceneName)
    {   _loading =true;
        animator.SetBool("FadeIn",true);
        animator.SetBool("FadeOut",false);
        yield return new WaitForSecondsRealtime(0.6f);

        AsyncOperation async = SceneManager.LoadSceneAsync(gameSceneName);
        async.completed+=OnLoadedScene;
        _loading =false;
        
    }

    public void OnLoadedScene(AsyncOperation obj)
    {
        animator.SetBool("FadeIn",false);
        animator.SetBool("FadeOut",true);
    }

    public void TickSceneChange(string sceneName)
    {   
        if (_loading) return;              // 正在加载 → 忽略
        StartCoroutine(LoadScene(sceneName));
    }
}
