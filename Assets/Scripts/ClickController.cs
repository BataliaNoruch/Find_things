using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class ClickController : MonoBehaviour
{
    public QuestText questText;
    public Material glow;
    public int foundObjects = 0;
    public GameObject endCanvas;
    public AudioSource audioS;
    public AudioClip clue;

    public AudioSource audioMusic;
    public List<AudioClip> musicList;
    //public Range range;
    [Range(0, 2)]
    public int range;

    //public CanvasController canvasController;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(questText.questList.Count);
        endCanvas.SetActive(false);
        
        int musicListIdx = range;
        var objectAS = audioMusic.GetComponent<AudioSource>();
        objectAS.PlayOneShot(musicList[musicListIdx]);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            

            if (Physics.Raycast(ray, out hit, 100))
            {
                // whatever tag you are looking for on your game object
                Debug.Log("hit" + hit.collider.name);
                GameObject hittedGameObject = hit.collider.gameObject;

                if (questText.questList.Contains(hittedGameObject.name))
                {
                    int pos = questText.questList.IndexOf(hittedGameObject.name);
                    questText.questList[pos] = "<color=red>" + hittedGameObject.name + "</color>";
                    questText.questText.text = questText.PrintItems(questText.questList);
                    audioS.PlayOneShot(clue);
                    MeshRenderer mesh = hittedGameObject.GetComponent<MeshRenderer>();
                    Material[] materials = new Material[] { mesh.material, glow };
                    mesh.materials = materials;
                    Destroy(hittedGameObject, 2);
                    foundObjects++;
                    if (questText.foodCount == foundObjects)
                    {
                        EndGame();
                    }
                }

            }
            
        }
    }
    public void EndGame()
    {
        endCanvas.SetActive(true);
       /* canvasController.GetComponent<GameObject[]>(canvass);
        {
            foreach (GameObject can in canvass)
            {
                can.SetActive(false);
            }
        }*/

    }
}
