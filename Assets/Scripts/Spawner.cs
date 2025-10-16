using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEditor.SearchService;
public enum Ways{UP,DOWN,RIGHT,LEFT}

public class Spawner : MonoBehaviour
{
    public GameObject numberObject;
    public GameObject mergeNumber;
    public LevelControl levelControl;
    public GameObject gameOverScreen;
    public Score bestScore;
    private Vector2 ButtonDownPoint;
    private Vector2 ButtonUpPoint;
    private bool isDown;
    public bool swapeBlock;
    public static Spawner Instance;
    public GameObject mailLevel;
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
        CreateNumberObject(2);
    }

    // Update is called once per frame
    void Update()
    {
        Swipe();
    }

    void Swipe()
    {
        if (swapeBlock) {
            return;
        }
        if (Input.GetMouseButtonDown(0))
        {
            ButtonDownPoint = Input.mousePosition;
            isDown = true;
        }
        if (isDown && Input.GetMouseButton(0))
        {
            ButtonUpPoint = Input.mousePosition;
            if (Vector2.Distance(ButtonDownPoint, ButtonUpPoint) < Screen.width * 0.05f)
            {
                return;
            }
            isDown = false;
            Ways way = SwipeWay(ButtonDownPoint, ButtonUpPoint);
            MoveNumberObjects(way);
            CreateNumberObject(1);
        }
    }

    void MoveNumberObjects(Ways way)
    {
        GameObject[] numberObjects = GameObject.FindGameObjectsWithTag("NumberObject");
        foreach (var obj in numberObjects)
        {
            obj.GetComponent<NumberObject>().isProcess = false;
        }
        if (Ways.RIGHT == way)
        {
            numberObjects = numberObjects.OrderByDescending(obj => obj.transform.position.x).ToArray();
        }
        else if (Ways.LEFT == way)
        {
            numberObjects = numberObjects.OrderBy(obj => obj.transform.position.x).ToArray();
        }
        else if (Ways.UP == way)
        {
            numberObjects = numberObjects.OrderByDescending(obj => obj.transform.position.z).ToArray();
        }
        else
        {
            numberObjects = numberObjects.OrderBy(obj => obj.transform.position.z).ToArray();
        }
        bool anyMerge = false;
        foreach (var obj in numberObjects)
        {
            Square[] squares = GameObject.FindObjectsByType<Square>(FindObjectsSortMode.None).Where(square_obj => (square_obj.numberObject != null && !square_obj.numberObject.isProcess) || square_obj.numberObject == null).ToArray();
            Square currectSquare = squares.Where(square_obj => square_obj.transform.position.x == obj.transform.position.x && square_obj.transform.position.z == obj.transform.position.z).Last();

            Square selectedSquare;
            bool isMerged;
            if (Ways.RIGHT == way)
            {
                squares = squares.Where(square_obj => square_obj.transform.position.z == obj.transform.position.z && square_obj.transform.position.x > obj.transform.position.x).OrderBy(square_obj => square_obj.transform.position.x).ToArray();
                (selectedSquare, isMerged) = SelectSquare(squares, obj);
            }
            else if (Ways.LEFT == way)
            {
                squares = squares.Where(square_obj => square_obj.transform.position.z == obj.transform.position.z && square_obj.transform.position.x < obj.transform.position.x).OrderByDescending(square_obj => square_obj.transform.position.x).ToArray();
                (selectedSquare, isMerged) = SelectSquare(squares, obj);
            }
            else if (Ways.UP == way)
            {
                squares = squares.Where(square_obj => square_obj.transform.position.x == obj.transform.position.x && square_obj.transform.position.z > obj.transform.position.z).OrderBy(square_obj => square_obj.transform.position.z).ToArray();
                (selectedSquare, isMerged) = SelectSquare(squares, obj);
            }
            else
            {
                squares = squares.Where(square_obj => square_obj.transform.position.x == obj.transform.position.x && square_obj.transform.position.z < obj.transform.position.z).OrderByDescending(square_obj => square_obj.transform.position.z).ToArray();
                (selectedSquare, isMerged) = SelectSquare(squares, obj);
            }

            if (selectedSquare != null)
            {
                obj.transform.position = new Vector3(selectedSquare.transform.position.x, 2, selectedSquare.transform.position.z);
                currectSquare.IsEmpty = true;
                selectedSquare.IsEmpty = false;
                if (isMerged)
                {
                    selectedSquare.SetNumberObject(selectedSquare.numberObject);
                    anyMerge = true;
                }
                else
                {
                    selectedSquare.SetNumberObject(obj.GetComponent<NumberObject>());
                }
                currectSquare.SetNumberObject(null);

            }
        }
        if (anyMerge)
        {
            mergeNumber.GetComponent<MergeNumber>().PlayMergeSound();
        }
        else
        {
            mergeNumber.GetComponent<MergeNumber>().PlaySound();
        }

        if (!mailLevel.activeInHierarchy) {
            levelControl.MoveCountControl();
            levelControl.TargetControl();
        }

    }

    Ways SwipeWay(Vector2 firstLocation, Vector2 lastLocation){
        Vector2 direction = lastLocation - firstLocation;
        Ways way;
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0){
                way = Ways.RIGHT;
            }
            else{
                way = Ways.LEFT;
            }
        }else{
            if (direction.y > 0)
            {
                way = Ways.UP;
            }
            else
            {
                way = Ways.DOWN;
            }
        }
        return way;
    }
    public void CreateNumberObject(int objectSize){
        for (int i = 0; i < objectSize; i++)
        {
            Square[] squares = GameObject.FindObjectsByType<Square>(FindObjectsSortMode.None).Where(square_obj => square_obj.IsEmpty).ToArray();
            if (squares.Length > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, squares.Length);
                Square randomSquare = squares[randomIndex];
                randomSquare.GetComponent<Square>().IsEmpty = false;
                Vector3 randomSquarePosition = randomSquare.transform.position;
                randomSquarePosition.y += 1f;
                GameObject newNumberObject = Instantiate(numberObject, randomSquarePosition, randomSquare.transform.rotation);
                newNumberObject.GetComponent<NumberObject>().CreateNumber();
                randomSquare.GetComponent<Square>().SetNumberObject(newNumberObject.GetComponent<NumberObject>());
            }
            else
            {
                gameOverScreen.SetActive(true);
            }
            bestScore.BestScoreText();
        }

    }

    (Square, bool) SelectSquare(Square[] squares, GameObject obj)
    {
        bool isMerged = false; 
        Square firstSquare = squares.Where(square_obj => !square_obj.IsEmpty).FirstOrDefault();
        if (firstSquare == null)
        {
            firstSquare = squares.Where(square_obj => square_obj.IsEmpty).LastOrDefault();
        }
        if (firstSquare != null && firstSquare.numberObject != null && firstSquare.numberObject.number == obj.GetComponent<NumberObject>().number)
        {
            isMerged = true;
            MergeNumber.Instance.MergeFunction(firstSquare, firstSquare.numberObject, obj.GetComponent<NumberObject>());
        }
        else if (firstSquare != null)
        {
            firstSquare = squares.Where(square_obj => square_obj.IsEmpty).LastOrDefault();
        }
        return (firstSquare, isMerged);
    }
}
