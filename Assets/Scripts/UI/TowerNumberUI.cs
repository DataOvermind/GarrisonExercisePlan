using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TowerNumberUI : MonoBehaviour
{   
    public TextMeshProUGUI label;
    public GameObject prefab;

    void Awake()
    {
        label =GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {   
        if(BuildTower.Instance._stock.ContainsKey(prefab))
        {
            label.text =BuildTower.Instance._stock[prefab].ToString();
        }
        else
        {
            label.text="0";
        }
        
    }
}
