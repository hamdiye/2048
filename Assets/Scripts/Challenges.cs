using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class Challenges : MonoBehaviour
{
    public Transform levelRoot;
    public int challengeLevelSize;
    public GameObject mainLevel;
    GameObject currentLevel;
    public Transform challengeContent;
    public GameObject challengeScreen;
    public static Challenges Instance;
    // Start is called before the first frame update
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        int panelSize = (challengeLevelSize / 16) + 1;
        int levelSize = 1;
        levelRoot = GameObject.Find("LevelRoot").transform;
        int userCurrentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        for (int i = 0; i < panelSize; i++)
        {
            GameObject background = new GameObject("BackgroundPanel");
            background.transform.SetParent(challengeContent, false);
            RectTransform rectTransform = background.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(1000, 1000);
            UnityEngine.UI.Image image = background.AddComponent<UnityEngine.UI.Image>();
            image.color = new Color32(159, 134, 103, 255);
            for (int x = 0; x < 4; x++)
            {
                for (int y = 0; y < 4; y++)
                {
                    if (levelSize <= challengeLevelSize)
                    {
                        GameObject button = new GameObject("Button");
                        button.transform.SetParent(background.transform, false);
                        UnityEngine.UI.Button buttonBtn = button.AddComponent<UnityEngine.UI.Button>();
                        int activeLevelSize = levelSize;
                        RectTransform rectTransformButton = button.AddComponent<RectTransform>();
                        rectTransformButton.sizeDelta = new Vector2(200, 200);
                        rectTransformButton.anchoredPosition = new Vector2(-345 + (230 * y), 345 - (230 * x));
                        UnityEngine.UI.Image buttonImage = button.AddComponent<UnityEngine.UI.Image>();

                        GameObject textObj = new GameObject("ButtonText");
                        textObj.transform.SetParent(button.transform, false);
                        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
                        tmp.text = levelSize.ToString();
                        tmp.alignment = TextAlignmentOptions.Center;
                        tmp.enableAutoSizing = true;
                        tmp.fontStyle = FontStyles.Bold;
                        tmp.fontSizeMin = 18;
                        tmp.fontSizeMax = 100;
                        tmp.color = new Color32(90, 90, 90, 255);

                        RectTransform rt = tmp.GetComponent<RectTransform>();
                        rt.anchorMin = Vector2.zero;
                        rt.anchorMax = Vector2.one;
                        rt.offsetMin = Vector2.zero;
                        rt.offsetMax = Vector2.zero;

                        if (levelSize < userCurrentLevel)
                        {
                            buttonBtn.onClick.AddListener(() => OpenLevel(activeLevelSize));
                            buttonImage.color = new Color32(236, 236, 112, 255);
                            tmp.color = Color.white;
                        }
                        else if (levelSize == userCurrentLevel)
                        {
                            buttonBtn.onClick.AddListener(() => OpenLevel(activeLevelSize));
                            buttonImage.color = new Color32(219, 208, 193, 255);
                        }
                        else
                        {
                            buttonImage.color = new Color32(190, 176, 157, 255);
                        }

                        levelSize++;
                    }

                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void OpenLevel(int level)
    {
        Debug.Log($"Challenge {level}: ");
        mainLevel.SetActive(false);
        challengeScreen.SetActive(false);
        if (currentLevel != null)
            Destroy(currentLevel);
        GameObject levelPrefab = Resources.Load<GameObject>($"ChallengeLevels/Level_{level}");
        if (levelPrefab != null)
        {
            currentLevel = Instantiate(levelPrefab, levelRoot);
            currentLevel.GetComponentInChildren<Level>().levelNameText.text = $"Challenge {level}: ";
            currentLevel.GetComponentInChildren<Level>().level = level;
            GameObject[] numberObjects = GameObject.FindGameObjectsWithTag("NumberObject");
            foreach (var obj in numberObjects)
            {
                Destroy(obj);
            }
            Square[] squares = GameObject.FindObjectsByType<Square>(FindObjectsSortMode.None);
            foreach (var square in squares)
            {
                square.IsEmpty = true;
                square.numberObject = null;
            }
            Spawner.Instance.CreateNumberObject(2);
            Spawner.Instance.swapeBlock = false;
            Spawner.Instance.levelControl = currentLevel.GetComponentInChildren<LevelControl>();
        }
    }
}
