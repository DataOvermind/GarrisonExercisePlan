using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeachButtonUI : MonoBehaviour
{   
    public GameObject teach;
    public Button button;
    bool isOpened =false;

    void Start()
    {   
        button =GetComponent<Button>();
        button.onClick.AddListener(OnClicked);
    }

    void OnClicked()
    {
        if(!isOpened)
        {
            teach.SetActive(true);
            isOpened =true;
        }
        else
        {
            teach.SetActive(false);
            isOpened =false;
        }
    }
}
