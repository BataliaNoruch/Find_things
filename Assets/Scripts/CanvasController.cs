using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasController : MonoBehaviour
{
    private GameObject[] canvass;
    public ClickController clickController;

    // Start is called before the first frame update
    void Start()
    {

        canvass = GameObject.FindGameObjectsWithTag("Arrows");
        foreach (GameObject can in canvass)
        {
            if (can.name == "CanvasKorytarz")
            {
                can.SetActive(true);
            }
            else
            {
                can.SetActive(false);
            }
        }
        /*
        mainCamera.enabled = true;
        mainListener.enabled = true;

        wannaCamera.enabled = false;
        wannaListener.enabled = false;
        zlewCamera.enabled = false;
        zlewListener.enabled = false;
        */
    }

    // Update is called once per frame
    void Update()
    {

        /*if (clickController.EndGame() == )
        {
            foreach (GameObject can in canvass)
            {
                can.SetActive(false);
            }
        }*/

    }

    public void GoToCanvas(GameObject canvas)
    {
        foreach (GameObject can in canvass)
        {
            if (can.name == canvas.name)
            {
                can.SetActive(true);
            }
            else
            {
                can.SetActive(false);
            }
        }
    }
}
