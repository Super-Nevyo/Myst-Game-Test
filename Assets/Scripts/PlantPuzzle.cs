using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlantPuzzle : MonoBehaviour
{
    private int _growthStage = 0;
    private int _water = 5;
    private int _growthHormone = 0;
    private int _fertalizer = 5;
    public UnityEvent PlantDied;
    public UnityEvent PuzzleSolved;
    private bool puzzleOver = false;
    [SerializeField] private GameObject plantStage1;
    [SerializeField] private GameObject plantStage2;
    [SerializeField] private GameObject plantStage3;
    [SerializeField] private TMP_Text tempMsg;
    private string _tempMsgText;

    public void AddToPlant(int water, int growthHormone, int fertalizer)
    {
        if (puzzleOver) return;
        _water += water;
        _growthHormone += growthHormone;
        _fertalizer += fertalizer;
        if (_growthHormone >= 10)
        {
            _growthStage += 1;
            _growthHormone -= 10;
            _water -= 10;
            _fertalizer -= 5;
        }
        if (_water <= 0 || _fertalizer <= 0)
        {
            PlantDied?.Invoke();
            puzzleOver = true;
            tempMsg.SetText("the plant is dead");
            return;
        }
        if (_water < 3) _tempMsgText = "The plant is heavily wilted<br>";
        else if (_water < 7) _tempMsgText = "The plant looks a bit dry<br>";
        else if (_water < 12) _tempMsgText = "The plant is moist<br>";
        else if (_water < 20) _tempMsgText = "The plant is dripping<br>";
        else
        {
            PlantDied?.Invoke();
            puzzleOver = true;
            tempMsg.SetText("the plant is dead of over watering");
            return;
        }
        if (_fertalizer < 2) _tempMsgText += "The plant looks a bit sick";
        else if (_fertalizer < 5) _tempMsgText += "The plant looks healthyish";
        else if (_fertalizer < 9) _tempMsgText += "The plant is almost glowing";
        else
        {
            PlantDied?.Invoke();
            puzzleOver = true;
            tempMsg.SetText("the plant is dead of not enough poop");
            return;
        }


        if (_growthStage >= 1) plantStage1.SetActive(true);
        if (_growthStage >= 2) plantStage2.SetActive(true);
        if (_growthStage >= 3)
        {
            plantStage3.SetActive(true);
            PuzzleSolved?.Invoke();
            puzzleOver = true;
            tempMsg.SetText("the puzzle is solved");
            return;
        }
        tempMsg.SetText(_tempMsgText);
    }



}
