using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public Parameters playerParameters;
    
    public BuildingManager bm;

    [Header("Head Bob Settings")]
    public float bobSpeed = 14f;
    public float bobAmount = 0.05f;
    public float bobReturnSpeed = 3f;
    public bool invertY = false;

    [Header("Combat Settings")]
    public float bodyCombatRotationSpeed = 20f;
    public float cameraCombatRotationSpeed = 5f;

    [Header("Building Mode")]
    public float buildMoveSpeed = 20f;
    public float zoomSpeed = 10f;
    public float minOrthSize = 2f;
    public float maxOrthSize = 15f;

    [Header("Fade Settings")]
    public UnityEngine.UI.Image fadeImage;
    public float fadeDuration = 0.3f;

    private float bobTimer = 0f;
    private bool isFading = false;
    private float gravity = -9.81f;
    private Vector3 velocity;

    void Start()
    {
        if (playerParameters.controller == null)
            playerParameters.controller = GetComponent<CharacterController>();
        if (playerParameters.controller == null)
            playerParameters.controller = gameObject.AddComponent<CharacterController>();
    }

    private float horizontalRotation;
    private float currentPitch = 0f;
    private Quaternion neckBoneAnimatorLocalRot;

    void Update()
    {
        // 1. Переключение режима строительства на Tab
        if (playerParameters.input.activeBuildingMode && !isFading)
        {
            StartCoroutine(FadeAndSwitchMode());
        }
        playerParameters.input.activeBuildingMode = false;
        
        // 2. Если мы в режиме строительства, управляем только им и выходим
        if (playerParameters.buildingmode) 
        {
            HandleBuildingMode();
            return; 
        }

        // 3. Логика мыши (ДО движения!)
        float mouseY = playerParameters.input.look.y * playerParameters.sensivityY;
        if (invertY) mouseY = -mouseY;
        currentPitch = Mathf.Clamp(currentPitch - mouseY, -75f, 75f);
        horizontalRotation += playerParameters.input.look.x * playerParameters.sensivityX;

        // 4. Поворот тела
        if (!playerParameters.inCombat && !playerParameters.isOnStairs)
        {
            Quaternion targetRot = Quaternion.Euler(0, horizontalRotation, 0);
            transform.rotation = targetRot;
        }

        // 5. Обработка движения (заполняем move)
        Vector3 move = Vector3.zero;
        
        if (!playerParameters.inCombat && !playerParameters.isOnStairs)
        {
            HandleNormalMovement(ref move); 
        }
        else if (playerParameters.inCombat)
        {
            if (playerParameters.enemy != null)
            {
                HandleCombatMovement(ref move);
            }
            else
            {
                StopMovement();
            }
        }

        // 6. Гравитация
        if (playerParameters.controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;
        else
            velocity.y += gravity * Time.deltaTime;

        // 7. Применяем движение (ОДИН РАЗ!)
        move.y = velocity.y;
        playerParameters.controller.Move(move * Time.deltaTime);

        // 8. Возврат тела в центр
        if (!playerParameters.inCombat && playerParameters.input.move == Vector2.zero)
        {
            SmoothBodyReturn();
        }

        // 9. Остальная логика (бой, оружие и т.д.)
        if (playerParameters.input.lockOnPressed) 
        {
            playerParameters.input.lockOnPressed = false; 
            ToggleCombatMode();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playerParameters.EquipWeapon(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            playerParameters.EquipWeapon(1);
        }
        else if (Input.GetKeyUp(KeyCode.CapsLock))
        {
            playerParameters.isRunning = !playerParameters.isRunning;
        }

        //HandleHeadBob();
    }

    private void ToggleCombatMode()
    {
        playerParameters.inCombat = !playerParameters.inCombat;

        if (playerParameters.inCombat)
        {
            playerParameters.enemy = FindTargetEnemy();
            
            if (playerParameters.enemy == null)
            {
                playerParameters.inCombat = false;
            }
        }
        else
        {
            playerParameters.enemy = null;
            playerParameters.SetMovement(0, 0, 0, 0); 
        }
    }

    private GameObject FindTargetEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject bestTarget = null;
        float closestAngle = 30f;
        float minDist = 20f;

        foreach (GameObject e in enemies)
        {
            Vector3 dirToEnemy = (e.transform.position - playerParameters.cameraHead.position).normalized;
            float angle = Vector3.Angle(playerParameters.cameraHead.forward, dirToEnemy);
            float dist = Vector3.Distance(transform.position, e.transform.position);

            if (angle < closestAngle && dist < minDist)
            {
                closestAngle = angle;
                bestTarget = e;
            }
        }

        if (bestTarget == null)
        {
            float smallRadius = 5f;
            foreach (GameObject e in enemies)
            {
                float dist = Vector3.Distance(transform.position, e.transform.position);
                if (dist < smallRadius)
                {
                    bestTarget = e;
                    smallRadius = dist;
                }
            }
        }

        return bestTarget;
    }

    public Transform neckBone;
    private Quaternion lastNeckRotaion;

    [Header("Horizontal Neck Limits")]
    public float maxHorizontalTwist = 50f;
    [Header("Limits")]
    public float minNeckPitch = -30f;
    public float maxNeckPitch = 40f;
    public float combatLookSmoothness = 20f;
    public float combatBobMultiplier = 0.5f;

    void LateUpdate()
    {
        if (isFading || playerParameters.buildingmode) return;
 
        if (playerParameters.inCombat && playerParameters.enemy != null)
        {
            Parameters targetParams = playerParameters.enemy.GetComponent<Parameters>();
            if (targetParams != null && targetParams.fightWheel != null)
            {
                Transform wheel = targetParams.fightWheel.transform;
                Vector3 targetDir = (wheel.position - playerParameters.cameraHead.position).normalized;
                playerParameters.cameraHead.rotation = Quaternion.Slerp(
                    playerParameters.cameraHead.rotation, 
                    Quaternion.LookRotation(targetDir), 
                    Time.deltaTime * 5f
                );


                horizontalRotation = playerParameters.cameraHead.eulerAngles.y;
                currentPitch = playerParameters.cameraHead.eulerAngles.x;
                if (currentPitch > 180) currentPitch -= 360;
            }
        }
        else
        {
            // Обычный режим: смотрим по мышке
            Quaternion targetRotation = Quaternion.Euler(currentPitch, horizontalRotation, 0);
        }

        if (!playerParameters.inCombat && !playerParameters.lockNeckRotation)
        {
            float bodyYaw = playerParameters.body.transform.localEulerAngles.y;
            float neckYaw = -Mathf.DeltaAngle(0, bodyYaw);
            neckYaw = Mathf.Clamp(neckYaw, -50f, 50f); 
            float neckPitch = Mathf.Clamp(currentPitch, -30f, 30f); 

            lastNeckRotaion = Quaternion.Slerp(lastNeckRotaion, Quaternion.Euler(neckPitch, neckYaw, 0), Time.deltaTime * 5f);
            neckBone.localRotation = lastNeckRotaion;

            playerParameters.cameraHead.position = playerParameters.CameraPosition.position;
            playerParameters.cameraHead.localRotation = Quaternion.Euler(currentPitch, 0, 0);
            playerParameters.cameraHead.rotation = Quaternion.Slerp(playerParameters.cameraHead.rotation, Quaternion.Euler(currentPitch, horizontalRotation, 0), Time.deltaTime * 0.1f);
        }
        else if(!playerParameters.inCombat)
        {
            lastNeckRotaion = Quaternion.Slerp(lastNeckRotaion, Quaternion.identity, Time.deltaTime * 5f);
            neckBone.localRotation = lastNeckRotaion;
            float angle = playerParameters.cameraHead.localEulerAngles.x;
            if (angle > 180) angle -= 360;
            currentPitch = Mathf.Clamp(angle, -75f, 75f);
        }

// --- HEAD BOB ---
float bobOffsetY = 0f;

if (playerParameters.input.move.magnitude > 0.1f && !playerParameters.movementLocked)
{
    // Зависимость от скорости
    float speedMultiplier = 1f + (playerParameters.currentSpeed / 5f); // 1-2
    float amountMultiplier = (playerParameters.currentSpeed / 100f); // 1-2
    float speedMult = playerParameters.inCombat ? 0.7f : 1.0f;
    
    bobTimer += Time.deltaTime * bobSpeed * speedMult * speedMultiplier;
    
    // Амплитуда от скорости
    float amplitudeMultiplier = 1f + (playerParameters.currentSpeed / 10f); // 1-1.5
    float currentBobAmount = (bobAmount + amountMultiplier) * amplitudeMultiplier;
    
    bobOffsetY = Mathf.Sin(bobTimer) * currentBobAmount;
    
    if (playerParameters.inCombat) bobOffsetY *= combatBobMultiplier;
}
else
{
    bobTimer = 0f;
}

Vector3 targetPos = playerParameters.CameraPosition.position;
targetPos.y += bobOffsetY;
playerParameters.cameraHead.position = targetPos;
    }

    private void HandleNormalMovement(ref Vector3 move)
    {
        if (playerParameters.input.move != Vector2.zero && !playerParameters.movementLocked)
        {
            Vector3 inputDir = new Vector3(playerParameters.input.move.x, 0, playerParameters.input.move.y);
            Vector3 moveDir = Quaternion.Euler(0f, horizontalRotation, 0f) * inputDir;
            float targetSpeed = 1.3f + playerParameters.currentSpeed;

            move = new Vector3(moveDir.x * targetSpeed, 0, moveDir.z * targetSpeed);
            
            RotateBodyVisual(playerParameters.input.move);
            //HandleHeadBob();
            playerParameters.SetMovement(Mathf.Sign(playerParameters.input.move.y), (int)Mathf.Sign(playerParameters.input.move.y));
        }
        else
        {
            move = Vector3.zero;
            StopMovement();
        }
    }

    private void HandleCombatMovement(ref Vector3 move)
    {
        if (playerParameters.enemy == null) return;

        bool isBusy = playerParameters.isAttacking || 
                     playerParameters.isPerfectBlocking || 
                     playerParameters.isHit;

        Parameters targetParams = playerParameters.enemy.GetComponent<Parameters>();
        if (targetParams == null || targetParams.fightWheel == null) return;
        
        Vector3 wheelPos = targetParams.fightWheel.transform.position;
        Vector3 toWheel = (wheelPos - transform.position).normalized;
        toWheel.y = 0; 

        // Поворот тела
        if (!isBusy && toWheel != Vector3.zero)
        {
            Quaternion directLook = Quaternion.LookRotation(toWheel);
            float angleDiff = Quaternion.Angle(transform.rotation, directLook);
            
            if (angleDiff > 0.5f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, directLook, Time.deltaTime * 10f);
            }
        }

        // Движение
        Vector2 input = playerParameters.input.move;
        if (input != Vector2.zero && !isBusy && !playerParameters.movementLocked)
        {
            Vector3 sideDir = Vector3.Cross(Vector3.up, toWheel).normalized;
            Vector3 moveDir = (toWheel * input.y + sideDir * input.x).normalized;
            
            float targetSpeed = 1.3f * playerParameters.currentSpeed; 
            move = new Vector3(moveDir.x * targetSpeed, 0, moveDir.z * targetSpeed);

            playerParameters.SetMovement(input.y, (int)Mathf.Sign(input.y), input.x, (int)Mathf.Sign(input.x));
            //HandleHeadBob();
        }
        else if (!isBusy)
        {
            move = Vector3.zero;
            StopMovement();
        }
    }

    private void StopMovement()
    {
        playerParameters.SetMovement(0f, 0, 0f, 0);
        bobTimer = 0f;
    }

    private void RotateBodyVisual(Vector2 moveInput)
    {
        float lookDir = (moveInput.y < 0) ? -1f : 1f;
        Vector3 visualDir = new Vector3(moveInput.x * lookDir, 0, moveInput.y * lookDir).normalized;
        
        if (visualDir != Vector3.zero)
        {
            playerParameters.body.transform.localRotation = Quaternion.Slerp(
                playerParameters.body.transform.localRotation,
                Quaternion.LookRotation(visualDir, Vector3.up),
                bodyCombatRotationSpeed * Time.deltaTime
            );
        }
    }

    private void SmoothBodyReturn()
    {
        playerParameters.body.transform.localRotation = Quaternion.Slerp(
            playerParameters.body.transform.localRotation, 
            Quaternion.identity, 
            bodyCombatRotationSpeed * Time.deltaTime
        );
    }

private void HandleHeadBob()
{
    // Если персонаж не двигается - не накапливаем таймер
    if (playerParameters.input.move == Vector2.zero || playerParameters.movementLocked)
    {
        // Плавно сбрасываем таймер к 0
        bobTimer = Mathf.Lerp(bobTimer, 0f, Time.deltaTime * bobReturnSpeed);
        return;
    }
    
    // Только когда двигаемся - накапливаем таймер
    float speedMult = playerParameters.inCombat ? 0.7f : 1.0f;
    bobTimer += Time.deltaTime * bobSpeed * speedMult;
}
    private void HandleBuildingMode()
    {
        var vcam = playerParameters.buildingCamera.GetComponent<CinemachineCamera>();
        if (vcam == null) return;

        Vector2 input = playerParameters.input.move;
        Transform camT = playerParameters.buildingCamera.transform;
        Vector3 forward = Vector3.ProjectOnPlane(camT.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(camT.right, Vector3.up).normalized;

        camT.position += (forward * input.y + right * input.x) * buildMoveSpeed * Time.deltaTime;
        vcam.Lens.OrthographicSize = Mathf.Clamp(vcam.Lens.OrthographicSize - (playerParameters.input.scrollValue * zoomSpeed), minOrthSize, maxOrthSize);
    }

    private IEnumerator FadeAndSwitchMode()
    {
        isFading = true;
        if (fadeImage != null) fadeImage.raycastTarget = true;
        yield return StartCoroutine(FadeRoutine(1f));

        playerParameters.buildingmode = !playerParameters.buildingmode;
        OnBuildingModeChanged();
        bm.ToggleBuildingMode();

        yield return StartCoroutine(FadeRoutine(0f));
        if (fadeImage != null) fadeImage.raycastTarget = false;
        isFading = false;
    }

    private IEnumerator FadeRoutine(float target)
    {
        fadeImage.enabled = true;
        float speed = 1f / fadeDuration;
        while (!Mathf.Approximately(fadeImage.color.a, target))
        {
            float a = Mathf.MoveTowards(fadeImage.color.a, target, speed * Time.deltaTime);
            fadeImage.color = new Color(0, 0, 0, a);
            yield return null;
        }
        if (target <= 0) fadeImage.enabled = false;
    }

    private void OnBuildingModeChanged()
    {
        if (playerParameters.buildingCamera != null)
        {
            if (playerParameters.buildingmode)
            {
                playerParameters.buildingCamera.transform.position = transform.position + Vector3.up * 10f;
                playerParameters.buildingCamera.transform.rotation = Quaternion.Euler(45f, transform.eulerAngles.y, 0f);
            }
        }
    }
}