using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
//using static UnityEditor.Progress;

public class QuestText : MonoBehaviour
{
   // public GameObject questPic;
    public TextMeshProUGUI questText;
    public GameObject[] znajdzka;
    private List<string> znajdzkaList = new List<string>();
    public int foodCount = 5;
    public List<string> questList = new List<string>();
    


    // Start is called before the first frame update
    void Start()
    {

        znajdzka = GameObject.FindGameObjectsWithTag("FindMe");
        foreach (var f in znajdzka)
        {
            znajdzkaList.Add(f.name);
        }

        for (int i = 0; i < foodCount; i++)
        {
            var ID = Random.Range(0, znajdzkaList.Count);
            questList.Add(znajdzkaList[ID]);

            znajdzkaList.Remove(znajdzkaList[ID]);

        }

        questText.text = PrintItems(questList);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string PrintItems(List<string> lista)
    {
        Debug.Log("TEST");
        string text = "";
        string lastItem = "";
        int duplicates = 0;
        lista.Sort();
        foreach (var item in lista)
        {

            if (lastItem != "")
            {
                if (item != lastItem)
                {
                    if (duplicates == 1)
                    {
                        text += "•" + lastItem.ToString() + "\n";
                    }
                    else
                    {
                        text += lastItem.ToString() + " x" + duplicates + "\n";
                    }
                    lastItem = item;
                    duplicates = 1;
                }
                else
                {
                    duplicates++;
                }
            }
            else
            {
                lastItem = item;
                duplicates++;
            }
        }

        if (duplicates == 1)
        {
            text += "•" + lastItem.ToString() + "\n";
        }
        else if (duplicates > 1)
        {
            text += lastItem.ToString() + " x" + duplicates + "\n";
        }
        return text;
        
    }
}
