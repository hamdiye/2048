using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NumberObject : MonoBehaviour
{
    public int number;
    public TextMeshProUGUI numberText;
    public Material color;
    public List<Material> materialList;
    public Boolean isProcess = false;
    public Boolean isTargetProcess = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void FillTheText(){
        numberText.text = number.ToString();
        ChangeMaterial(number);
    }

    public void CreateNumber(){
        number = (int)Mathf.Pow(2, UnityEngine.Random.Range(1, 3));
        FillTheText();
    }

    public void ChangeMaterial(int NewNumber){
        gameObject.GetComponent<Renderer>().material = materialList[FindMaterialIndex(NewNumber)];
    }

    private int FindMaterialIndex(int number){
        int tempNumber = number;
        int index = 0;
        while(true){
            tempNumber /= 2;
            index += 1;
            if (tempNumber == 1){
                break;
            }
        }
        return index;
    }

}
