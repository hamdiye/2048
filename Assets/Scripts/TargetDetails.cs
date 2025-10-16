using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEditor.SearchService;
[System.Serializable]
public class TargetDetails
{
    public int level;
    public int number;
    public int size;
    public int complete_of_size = 0;
}