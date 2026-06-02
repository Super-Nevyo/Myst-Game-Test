using UnityEngine;

public class PuzzleHandler : MonoBehaviour
{
    [SerializeField] PlantPuzzle puzzle;

    public void Water()
    {
        puzzle.AddToPlant(5, 2, 0);
    }
    public void Fertalize()
    {
        puzzle.AddToPlant(-3, 0, 2);
    }
    public void Hormone()
    {
        puzzle.AddToPlant(1, 5, 1);
    }
}
