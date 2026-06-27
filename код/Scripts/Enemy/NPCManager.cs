/*using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class NPCManager : MonoBehaviour
{
    [Header("Pathfinding Settings")]
    [SerializeField] private int maxSimultaneousPathCalculations = 10;
    
    private List<Enemy> allNPCs = new List<Enemy>();
    private Queue<Enemy> pathCalculationQueue = new Queue<Enemy>();
    private int currentCalculations = 0;
    
    public static NPCManager Instance { get; private set; }
    
    private void Awake()
    {
        Instance = this;
    }
    
    public void RegisterNPC(Enemy npc)
    {
        if (!allNPCs.Contains(npc))
        {
            allNPCs.Add(npc);
        }
    }
    
    public void UnregisterNPC(Enemy npc)
    {
        allNPCs.Remove(npc);
    }
    
    public void RequestPathCalculation(Enemy npc)
    {
        if (currentCalculations < maxSimultaneousPathCalculations)
        {
            StartCoroutine(CalculatePathAsync(npc));
        }
        else
        {
            pathCalculationQueue.Enqueue(npc);
        }
    }
    
    private System.Collections.IEnumerator CalculatePathAsync(Enemy npc)
    {
        currentCalculations++;
        
        // Асинхронный расчет пути
        var path = new NavMeshPath();
        if (npc.Target != null)
        {
            npc.Agent.CalculatePath(npc.Target.position, path);
            
            // Ждем завершения расчета (исправленная строка)
            while (!npc.Agent.hasPath)
                yield return null;
                
            if (path.status == NavMeshPathStatus.PathComplete)
            {
                npc.Agent.SetPath(path);
            }
        }
        
        currentCalculations--;
        
        // Обрабатываем следующего в очереди
        if (pathCalculationQueue.Count > 0)
        {
            RequestPathCalculation(pathCalculationQueue.Dequeue());
        }
    }
}*/