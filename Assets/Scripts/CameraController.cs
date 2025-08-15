using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private GameObject[] cameraList;

    // Start is called before the first frame update
    void Start()
    {
        
        cameraList = GameObject.FindGameObjectsWithTag("MainCamera");
        Debug.Log("ilosc kamer 1: " + cameraList.Length, this);  
        foreach (GameObject cam in cameraList)
        {
            if (cam.name == "KorytarzCamera")
            {
                cam.SetActive(true);
            }
            else
            {
                cam.SetActive(false);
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
        Debug.Log("ilosc kamer 1: " + cameraList.Length);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("ilosc kamer 1: " + cameraList.Length, this);

    }

    public void GoToCamera(GameObject camera)
    {
        
        foreach (GameObject cam in cameraList)
        {
            Debug.Log("ilsoc kamer 2: " + cameraList.Length);
            Debug.Log(camera + ", " + cam);
            if (cam.name == camera.name)
            {
                Debug.Log("TEST");
                cam.SetActive(true);
            }
            else
            {
                cam.SetActive(false);
            }
        }
    }

    public void GoToZlew()
    {/*
        mainCamera.enabled = false;
        mainListener.enabled = false;
        zlewCamera.enabled=true;
        zlewListener.enabled=true;
        */
    }

    public void GoToWanna(GameObject obj)
    {
        //mainCamera.enabled = false;
        //mainListener.enabled = false;
        //wannaCamera.enabled=true;
        //wannaListener.enabled=true;
    }

    public void GoToMain()
    {
        /*
        mainCamera.enabled = true;
        mainListener.enabled = true;

        wannaCamera.enabled = false;
        wannaListener.enabled = false;
        zlewCamera.enabled = false;
        zlewListener.enabled = false;
        */
    }
}
