using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelUpUI : MonoBehaviour
{
   Button button;
   public TextMeshProUGUI label;//拖文本显示UI
   public AudioClip audioClip;

    void Awake()
    {
        button = GetComponent<Button>();
    }

     void Start()
    {
        UpdateText(1);
        button.onClick.AddListener(LevelUpButtonClicked);
    }

    public void LevelUpButtonClicked()
    {
        if(ShopManager.Instance.TryLevelUp())//尝试升级，并返回是否升本成功
        {   
            AudioManager.Instance.PlaySFX(audioClip);
            UpdateText(ShopManager.Instance.currentLevel);
        }        
    }

    void UpdateText(int currentLevel)
    {   
        switch(currentLevel)
        {
            case 1:
                label.text="I";
                break;
            case 2:
                label.text="II";
                break;
            case 3:
                label.text="III";
                break;
            case 4:
                label.text="IV";
                break;
            case 5:
                label.text="V";
                break;   

        }
       
       
    }
}
