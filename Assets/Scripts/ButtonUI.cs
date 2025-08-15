using System.Collections;
using System.Collections.Generic;
using TMPro;
//using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UIElements;

public class ButtonUI : MonoBehaviour
{
    public GameObject quest;
    //public ImageEditor quest;
    public TextMeshProUGUI text;
    public GameObject whenIn;
    public GameObject whenOut;
    

    // Start is called before the first frame update
    void Start()
    {
        whenIn.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void WhenIn()
    {
        quest.SetActive(true);
        
        //text.enabled = true;
        whenOut.SetActive(true);
        whenIn.SetActive(false);
    }
    public void WhenOut()
    {
        quest.SetActive(false);
        //quest.SetEnabled(false);
        //text.enabled = false;
        whenOut.SetActive(false);
        whenIn.SetActive(true); 

    }

}
