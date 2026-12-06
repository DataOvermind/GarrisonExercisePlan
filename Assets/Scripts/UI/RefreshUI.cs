using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RefreshUI : MonoBehaviour
{
  Button button;

    void Awake()
    {
        button = GetComponent<Button>();
    }

     void Start()
    {
            button.onClick.AddListener(RefreshButtonClicked);
    }

    public void RefreshButtonClicked()
    {
        ShopManager.Instance.TryRefresh();
    }
}
