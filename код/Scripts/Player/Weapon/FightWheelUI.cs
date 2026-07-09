using UnityEngine;
using UnityEngine.UI;

public class FightWheelUI : MonoBehaviour
{
    [Header("Settings")]
    public Color defaultColor = Color.white;
    public Color activeColor = Color.red;
    
    [Header("References")]
    public WeaponController weaponController;
    public Image[] directionImages; 

    private void Update()
    {
        if (weaponController == null || weaponController.parameters == null) return;

        
        LookAtCamera();

        
        UpdateSegments();
    }

    private void LookAtCamera()
    {
        
        transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                         Camera.main.transform.rotation * Vector3.up);
    }

    private void UpdateSegments()
    {
        
        int currentDirIndex = (int)weaponController.parameters.windUpDirection;

        for (int i = 0; i < directionImages.Length; i++)
        {
            if (directionImages[i] == null) continue;

            
            if (i == currentDirIndex)
            {
                directionImages[i].color = activeColor;
            }
            else
            {
                directionImages[i].color = defaultColor;
            }
        }
    }
}