using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TMPro;
using UnityEngine;

public class LevelControl : MonoBehaviour
{
    public int moveCount;
    public List<TargetDetails> targets;
    public GameObject targetPrefab;
    public GameObject targetRoot;
    public GameObject moveCountText;
    public GameObject gameOverScreen;
    public GameObject winnerScreen;
    List<GameObject> spawnedTargets = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < targets.Count; i++)
        {
            GameObject target = Instantiate(targetPrefab, targetRoot.transform);
            target.transform.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text = targets[i].number.ToString();
            target.transform.GetChild(1).transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = targets[i].size.ToString();
            spawnedTargets.Add(target);
        }
        MoveCountUpdate();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void MoveCountUpdate()
    {
        moveCountText.GetComponent<TextMeshProUGUI>().text = moveCount.ToString();
    }
    public void MoveCountControl()
    {
        moveCount--;
        MoveCountUpdate();
        if (moveCount == 0)
        {
            gameOverScreen.SetActive(true);
            Spawner.Instance.swapeBlock = true;
        }
    }

    public void TargetControl()
    {
        List<GameObject> numberObjects = GameObject.FindGameObjectsWithTag("NumberObject").Where(number => !number.GetComponent<NumberObject>().isTargetProcess).ToList();
        bool isComplete = true;
        foreach (var target in targets)
        {
            GameObject[] targetObjects = numberObjects.Where(numberObje => numberObje.GetComponent<NumberObject>().number == target.number).ToArray();
            target.complete_of_size += targetObjects.Count();
            foreach (var targetObje in targetObjects)
            {
                targetObje.GetComponent<NumberObject>().isTargetProcess = true;
            }
            ;
            GameObject selectedTarget = spawnedTargets.Where(selectedTarget => selectedTarget.transform.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text == target.number.ToString()).First();
            selectedTarget.transform.GetChild(1).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = target.complete_of_size.ToString();
            if (target.complete_of_size < target.size)
            {
                isComplete = false;
            }
            else
            {
                selectedTarget.GetComponent<UnityEngine.UI.Image>().color = new Color32(1, 171, 16, 255);
            }
        }
        ;
        if (isComplete)
        {
            MissionComplete();
        }
    }

    public void MissionComplete()
    {
        winnerScreen.SetActive(true);
        Spawner.Instance.swapeBlock = true;
    }

    public void MissionFail()
    {
        gameOverScreen.SetActive(true);
        Spawner.Instance.swapeBlock = true;
    }

}
