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
    [SerializeField] private LayerMask enemyLayer = 1 << 8; // Слой Enemy
    [SerializeField] private LayerMask obstacleLayer = 1; // Слой Default для препятствий
    
    // Компоненты
    private PlayerInput playerInput;
    private Camera mainCamera;
    private Parameters parameters;
    
    // Input Actions
    private InputAction focusAction;
    
    // Состояния
    private Enemy currentFocusedEnemy = null;
    private bool isFocusing = false;
    
    // Список доступных врагов для фокуса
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
        
        // Автоматически расфокусируемся если враг умер или ушел далеко
        if (isFocusing && currentFocusedEnemy != null)
        {
            /*if (!currentFocusedEnemy.CanBeFocused())
            {
                ClearFocus();
            }*/
        }
    }

    private void FindAvailableEnemies()
    {
        availableEnemies.Clear();
        
        // Ищем всех врагов в радиусе по тегу
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        
        foreach (GameObject enemyObj in allEnemies)
        {
            Enemy enemy = enemyObj.GetComponent<Enemy>();
            if (enemy != null )//&& enemy.CanBeFocused())
            {
                // Проверяем расстояние
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= focusRange)
                {
                    // Проверяем угол между игроком и врагом
                    Vector3 directionToEnemy = (enemy.transform.position - transform.position).normalized;
                    float angle = Vector3.Angle(transform.forward, directionToEnemy);
                    
                    if (angle <= focusAngle / 2f)
                    {
                        availableEnemies.Add(enemy);
                    }
                }
            }
        }
        
        // Сортируем по расстоянию (ближайшие первыми)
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
            // Пытаемся найти врага в направлении камеры
            Enemy enemy = FindEnemyInCameraDirection();
            if (enemy != null)
            {
                SetFocus(enemy);
            }
            else
            {
                // Если не нашли по камере, пробуем найти ближайшего
                FocusOnNearestEnemy();
            }
        }
        else
        {
            // Расфокусировка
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

        // Бросаем луч из камеры вперед
        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * cameraRayDistance, Color.blue, 2f);

        if (Physics.Raycast(ray, out hit, cameraRayDistance, enemyLayer))
        {
            // Попали во врага
            Enemy enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)// && enemy.CanBeFocused())
            {
                return enemy;
            }
        }

        // Если лучом не попали, ищем врагов в конусе перед камерой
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

            // Проверяем находится ли враг в конусе обзора камеры
            Vector3 viewportPoint = mainCamera.WorldToViewportPoint(enemy.transform.position);
            
            // Враг должен быть в пределах экрана (0-1 по X и Y) и перед камерой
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

        // Выбираем ближайшего врага
        Enemy closestEnemy = availableEnemies[0];
        
        if (closestEnemy != null)
        {
            SetFocus(closestEnemy);
        }
    }

// В методе SetFocus() добавьте правильное отображение стрелочек:

// В методе SetFocus():

private void SetFocus(Enemy enemy)
{
    // Снимаем фокус с предыдущего врага
    if (currentFocusedEnemy != null)
    {
       // currentFocusedEnemy.SetFocus(gameObject, false);
        //currentFocusedEnemy.HideDirectionIndicators();
    }

    // Устанавливаем фокус на нового врага
    currentFocusedEnemy = enemy;
    isFocusing = true;
    
    if (currentFocusedEnemy != null)
    {
        //currentFocusedEnemy.SetFocus(gameObject, true);
        
        // Показываем стрелочки с текущим направлением
        WeaponController weaponController = GetComponent<WeaponController>();
        if (weaponController != null)
        {
            //int currentDirection = weaponController.GetCurrentAttackDirection();
           /// currentFocusedEnemy.UpdateDirectionIndicator(currentDirection, Color.red, Color.white);
        }
        
        EnterCombatState();
        
        // Сбрасываем движение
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
            //currentFocusedEnemy.SetFocus(gameObject, false);
            
            // Скрываем стрелочки
           // currentFocusedEnemy.HideDirectionIndicators();
            
        }
        
        currentFocusedEnemy = null;
        isFocusing = false;
        
        // Выходим из состояния боя
        ExitCombatState();
    }

    private void EnterCombatState()
    {
        // Входим в состояние боя через единый метод
        if (parameters != null)
        {
            parameters.SetCombatState(true);
        }
        
    }

    private void ExitCombatState()
    {
        // Выходим из состояния боя через единый метод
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

    // Gizmos для визуализации в редакторе
    private void OnDrawGizmosSelected()
    {
        // Диапазон фокусировки
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, focusRange);
        
        // Угол фокусировки
        Vector3 leftBound = Quaternion.Euler(0, -focusAngle / 2, 0) * transform.forward * focusRange;
        Vector3 rightBound = Quaternion.Euler(0, focusAngle / 2, 0) * transform.forward * focusRange;
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position + Vector3.up, leftBound);
        Gizmos.DrawRay(transform.position + Vector3.up, rightBound);
        
        // Луч из камеры
        if (mainCamera != null)
        {
            Gizmos.color = Color.magenta;
            Vector3 cameraForward = mainCamera.transform.forward * cameraRayDistance;
            Gizmos.DrawRay(mainCamera.transform.position, cameraForward);
        }
        
        // Текущий фокус
        if (currentFocusedEnemy != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position + Vector3.up * 2f, currentFocusedEnemy.transform.position + Vector3.up * 2f);
        }
        
        // Доступные враги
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