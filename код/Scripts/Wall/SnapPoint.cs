using UnityEngine;

public class SnapPoint : MonoBehaviour
{
    public enum SnapType
    {
        None = 0,
        Wall = 1,
        Foundation = 2,
        Tower = 3,
        Gate = 4,
        Moat = 5,
        Ladder = 6
    }
    
    public SnapType snapType = SnapType.None;
    public bool isOccupied = false;
}