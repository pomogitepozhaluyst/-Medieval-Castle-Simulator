using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class EnemyFocusSystem : MonoBehaviour
{
    [Header("Focus Settings")]
    [SerializeField] private float focusRange = 10f;
    [SerializeField] private float focusAngle = 60f;
    [SerializeField] private float cameraRayDistance = 15f;
    
    [Header("Auto Focus Settings")]
    [SerializeField] private LayerMask enemyLayer = 1 << 8; 
    [SerializeField] private LayerMask obstacleLayer = 1; 
    
    
    private PlayerInput playerInput;
    private Camera mainCamera;
    private Parameters parameters;
    
    
    private InputAction focusAction;
    
    
    private Enemy currentFocusedEnemy = null;
    private bool isFocusing = false;
    
    
    private List<Enemy> availableEnemies = new List<Enemy>();

    public Enemy CurrentFocusedEnemy => currentFocusedEnemy;
    public bool IsFocusing => isFocusing;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        parameters = GetComponent<Parameters>();
        mainCamera = Camera.main;
        
        focusAction = playerInput.actions["Focus"];
        focusAction.started += OnFocusStarted;
    }

    private void OnDestroy()
    {
        focusAction.started -= OnFocusStarted;
    }

    private void Update()
    {
        FindAvailableEnemies();
        UpdateParameters();
        
        
        if (isFocusing && currentFocusedEnemy != null)
        {
            
        }
    }

    private void FindAvailableEnemies()
    {
        availableEnemies.Clear();
        
        
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        
        foreach (GameObject enemyObj in allEnemies)
        {
            Enemy enemy = enemyObj.GetComponent<Enemy>();
            if (enemy != null )
            {
                
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= focusRange)
                {
                    
                    Vector3 directionToEnemy = (enemy.transform.position - transform.position).normalized;
                    float angle = Vector3.Angle(transform.forward, directionToEnemy);
                    
                    if (angle <= focusAngle / 2f)
                    {
                        availableEnemies.Add(enemy);
                    }
                }
            }
        }
        
        
        availableEnemies.Sort((a, b) => 
            Vector3.Distance(transform.position, a.transform.position)
            .CompareTo(Vector3.Distance(transform.position, b.transform.position)));
    }

    private void UpdateParameters()
    {
        if (parameters != null)
        {
            parameters.enemy = currentFocusedEnemy != null ? currentFocusedEnemy.gameObject : null;
            parameters.SetCombatState(isFocusing);
        }
    }

    private void OnFocusStarted(InputAction.CallbackContext context)
    {
        if (!isFocusing)
        {
            
            Enemy enemy = FindEnemyInCameraDirection();
            if (enemy != null)
            {
                SetFocus(enemy);
            }
            else
            {
                
                FocusOnNearestEnemy();
            }
        }
        else
        {
            
            ClearFocus();
        }
    }

    public void FindEnemyInCameraDirection2()
    {
        Enemy enemy = FindEnemyInCameraDirection();
        if (enemy != null)
        {
            SetFocus(enemy);
        }
        else
        {
            FocusOnNearestEnemy();
        }
    }

    private Enemy FindEnemyInCameraDirection()
    {
        if (mainCamera == null) return null;

        
        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * cameraRayDistance, Color.blue, 2f);

        if (Physics.Raycast(ray, out hit, cameraRayDistance, enemyLayer))
        {
            
            Enemy enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                return enemy;
            }
        }

        
        return FindEnemyInCameraCone();
    }

    private Enemy FindEnemyInCameraCone()
    {
        if (mainCamera == null) return null;

        float closestDistance = float.MaxValue;
        Enemy closestEnemy = null;

        foreach (Enemy enemy in availableEnemies)
        {
            if (enemy == null) continue;

            
            Vector3 viewportPoint = mainCamera.WorldToViewportPoint(enemy.transform.position);
            
            
            if (viewportPoint.z > 0 && 
                viewportPoint.x >= 0.3f && viewportPoint.x <= 0.7f &&
                viewportPoint.y >= 0.3f && viewportPoint.y <= 0.7f)
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemy;
                }
            }
        }

        if (closestEnemy != null)
        {
        }

        return closestEnemy;
    }

    private void FocusOnNearestEnemy()
    {
        if (availableEnemies.Count == 0)
        {
            return;
        }

        
        Enemy closestEnemy = availableEnemies[0];
        
        if (closestEnemy != null)
        {
            SetFocus(closestEnemy);
        }
    }





private void SetFocus(Enemy enemy)
{
    
    if (currentFocusedEnemy != null)
    {
       
        
    }

    
    currentFocusedEnemy = enemy;
    isFocusing = true;
    
    if (currentFocusedEnemy != null)
    {
        
        
        
        WeaponController weaponController = GetComponent<WeaponController>();
        if (weaponController != null)
        {
            
           
        }
        
        EnterCombatState();
        
        
        if (parameters != null)
        {
            parameters.SetMovement(0f, 0, 0f, 0);
        }
        
    }
}
    public void ClearFocus()
    {
        if (currentFocusedEnemy != null)
        {
            
            
            
           
            
        }
        
        currentFocusedEnemy = null;
        isFocusing = false;
        
        
        ExitCombatState();
    }

    private void EnterCombatState()
    {
        
        if (parameters != null)
        {
            parameters.SetCombatState(true);
        }
        
    }

    private void ExitCombatState()
    {
        
        if (parameters != null)
        {
            parameters.SetCombatState(false);
            parameters.enemy = null;
        }
        
    }

    public void SwitchFocus()
    {
        if (!isFocusing || availableEnemies.Count <= 1) return;

        int currentIndex = availableEnemies.IndexOf(currentFocusedEnemy);
        int nextIndex = (currentIndex + 1) % availableEnemies.Count;
        
        SetFocus(availableEnemies[nextIndex]);
    }

    
    private void OnDrawGizmosSelected()
    {
        
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, focusRange);
        
        
        Vector3 leftBound = Quaternion.Euler(0, -focusAngle / 2, 0) * transform.forward * focusRange;
        Vector3 rightBound = Quaternion.Euler(0, focusAngle / 2, 0) * transform.forward * focusRange;
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position + Vector3.up, leftBound);
        Gizmos.DrawRay(transform.position + Vector3.up, rightBound);
        
        
        if (mainCamera != null)
        {
            Gizmos.color = Color.magenta;
            Vector3 cameraForward = mainCamera.transform.forward * cameraRayDistance;
            Gizmos.DrawRay(mainCamera.transform.position, cameraForward);
        }
        
        
        if (currentFocusedEnemy != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position + Vector3.up * 2f, currentFocusedEnemy.transform.position + Vector3.up * 2f);
        }
        
        
        Gizmos.color = Color.yellow;
        foreach (Enemy enemy in availableEnemies)
        {
            if (enemy != null)
            {
                Gizmos.DrawWireSphere(enemy.transform.position + Vector3.up * 1.5f, 0.5f);
            }
        }
    }
}