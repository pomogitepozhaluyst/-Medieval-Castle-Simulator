using UnityEngine;

public class BowController : Weapon
{

    public float bowPower;


    public float tension = 0f;
    public Animator animator;
    public GameObject arrow;
    public Transform bowString;
    public Transform centerBow;
    public float staminaUsage = 10f;

    bool takeBowString = false;
public Transform FindInSystem(Transform root, string nameToFind)
{
    // Проверяем, не является ли сам корень искомым объектом
    if (root.name == nameToFind)
        return root;

    // Перебираем всех детей текущего объекта
    foreach (Transform child in root)
    {
        // Рекурсивно ищем в ветке ребенка
        Transform found = FindInSystem(child, nameToFind);
        if (found != null)
            return found;
    }

    return null;
}
    void Start()
    {
        //centerBow = FindInSystem(humanParameters.transform, "thumb.02.L");
    }
 void LateUpdate()
 {
        if (takeBowString)
        {
            bowString.position = humanParameters.RightHand.position;
            
        }
        HandleRotation();
 }
 public override void HandleInput() 
    {
        

        // Если кнопка зажата — заряжаем
        if (Input.GetMouseButton(0) && humanParameters.HasEnoughStamina(10f)) 
        {
            humanParameters.UseStamina(staminaUsage * Time.deltaTime);
            
            tension = Mathf.MoveTowards(tension, 1f, Time.deltaTime * humanParameters.strenght);
            humanParameters.animator.SetFloat("tension", tension);
            animator.SetFloat("tension", Time.deltaTime * humanParameters.strenght);
        }
        else 
        {
            if (isGot && (Input.GetMouseButtonUp(0) || !humanParameters.HasEnoughStamina(10f))) 
            {
                takeBowString = false;
                isGot = false;
                tension = 0f;
                humanParameters.animator.SetBool("isShooting", true);
                humanParameters.animator.SetBool("isNeedRecharging", true);
                animator.SetBool("isShooting", true);
                if (arrow != null)
                {
                    arrow.transform.SetParent(null);
                    arrow.transform.LookAt(centerBow);
                    arrow.GetComponent<Arrow>().bowPower = bowPower;
                    arrow.GetComponent<Arrow>().isActive = true;
                    arrow.GetComponent<Arrow>().parentHuman = humanParameters.gameObject;
                    arrow.GetComponent<Rigidbody>().isKinematic = false;
                    arrow.GetComponent<Rigidbody>().AddForce(arrow.transform.forward * bowPower, ForceMode.Impulse);
                    //arrow.GetComponent<CapsuleCollider>().isTrigger = false;
                    arrow = null;
                }
            }
            
            tension = Mathf.MoveTowards(tension, 0f, Time.deltaTime * 2f);
            animator.SetFloat("tension", -1f);
            humanParameters.animator.SetFloat("tension", tension);
        }
        
    }


[SerializeField] private float rotationSpeed = 2f;
[SerializeField] private float minPitch = -45f; // Ограничение взгляда вниз
[SerializeField] private float maxPitch = 25f;  // Ограничение взгляда вверх

private float currentPitch = 0f;
public float returningSpeed = 20f;
public Quaternion lastHumanParameters;
public void HandleRotation()
{
    if (humanParameters.upperBody == null || humanParameters == null) return;
    
    if (tension > 0f){

        humanParameters.lockNeckRotation = true;
        
        float mouseY = humanParameters.input.look.y;
        float newPitch = currentPitch - mouseY * rotationSpeed;
        newPitch = Mathf.Clamp(newPitch, minPitch, maxPitch);

        if (Mathf.Abs(newPitch - currentPitch) > 0.01f)
        {
            currentPitch = newPitch;
        }

        Quaternion pitchRotation = Quaternion.AngleAxis(currentPitch, humanParameters.transform.right);
        humanParameters.upperBody.rotation = pitchRotation * humanParameters.upperBody.rotation;
        

        
        if (isGot)
        {
           /* Quaternion targetRotation = Quaternion.AngleAxis(currentPitch, humanParameters.transform.right) * humanParameters.upperBody.rotation;
            lastHumanParameters = Quaternion.Slerp(lastHumanParameters, targetRotation, Time.deltaTime * 5f);
            humanParameters.upperBody.rotation = lastHumanParameters;*/
            humanParameters.cameraHead.rotation = Quaternion.Slerp(humanParameters.cameraHead.rotation, Quaternion.LookRotation((centerBow.position-humanParameters.cameraHead.position).normalized), Time.deltaTime * 2f);
            
        }
        humanParameters.cameraHead.eulerAngles = new Vector3(humanParameters.cameraHead.eulerAngles.x, humanParameters.cameraHead.eulerAngles.y, 0f);
    }
    else
    {
        humanParameters.lockNeckRotation = false;
        currentPitch = Mathf.MoveTowards(currentPitch, 0f, Time.deltaTime * returningSpeed);
        Quaternion pitchRotation = Quaternion.AngleAxis(currentPitch, humanParameters.transform.right);
        humanParameters.upperBody.rotation = pitchRotation * humanParameters.upperBody.rotation;

        /*Quaternion targetRotation = Quaternion.AngleAxis(currentPitch, humanParameters.transform.right) * humanParameters.upperBody.rotation;
        lastHumanParameters = Quaternion.Slerp(lastHumanParameters, targetRotation, Time.deltaTime * 5f);
        humanParameters.upperBody.rotation = lastHumanParameters;*/

       // humanParameters.cameraHead.position = humanParameters.CameraPosition.position;
    }

    if ((humanParameters.cameraHead.position - humanParameters.CameraPosition.position).magnitude > 0.0001f)
    {
        humanParameters.cameraHead.position = humanParameters.CameraPosition.position;
        //humanParameters.cameraHead.position = humanParameters.CameraPosition.position;
        //humanParameters.cameraHead.position = Vector3.MoveTowards(humanParameters.cameraHead.position, humanParameters.CameraPosition.position, Time.deltaTime*5f);
    }
}


    public void RechargePart1()
    {
        arrow = Instantiate(humanParameters.arrows[0], humanParameters.RightHand);
        arrow.transform.localPosition = Vector3.zero;
        arrow.transform.localEulerAngles = new Vector3(283.630524f,99.6273499f,15.7801704f);
    }
    public void RechargePart2()
    {
        arrow.transform.SetParent(bowString);   
        takeBowString = true;     
    }


    public void Prepare()
    {
        isGot = true;        
    }

    bool isGot;

    void Update()
    {
        if (arrow != null && arrow.transform.parent == bowString)
        {
            //Vector3(-0.00159999996,0.0450999998,-0.0164999999)
            //Vector3(285.148193,33.9249725,328.997345)
            arrow.transform.LookAt(centerBow.position);
            arrow.transform.localPosition = Vector3.MoveTowards(arrow.transform.localPosition, new Vector3(-0.00159999996f,0.0450999998f,-0.0164999999f), Time.deltaTime);
            arrow.transform.rotation = Quaternion.Slerp(arrow.transform.rotation, Quaternion.Euler(new Vector3(arrow.transform.eulerAngles.x, arrow.transform.eulerAngles.y, 328.997345f)), Time.deltaTime);
        }
        else if (!humanParameters.animator.GetBool("isNeedRecharging") && arrow == null)
        {
            humanParameters.animator.SetBool("isNeedRecharging", true);
        }

        humanParameters.animator.SetBool("isShooting", false);
        animator.SetBool("isShooting", false);
        HandleInput();
    }
}
