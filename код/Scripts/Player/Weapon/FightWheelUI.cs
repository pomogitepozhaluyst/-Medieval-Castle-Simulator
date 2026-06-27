using UnityEngine;
using UnityEngine.UI;

public class FightWheelUI : MonoBehaviour
{
    [Header("Settings")]
    public Color defaultColor = Color.white;
    public Color activeColor = Color.red;
    
    [Header("References")]
    public WeaponController weaponController;
    public Image[] directionImages; // Сюда перетащите 5 картинок из Canvas

    private void Update()
    {
        if (weaponController == null || weaponController.parameters == null) return;

        // Поворачиваем колесо к камере, чтобы оно всегда было "лицом" к игроку/экрану
        LookAtCamera();

        // Обновляем цвета сегментов
        UpdateSegments();
    }

    private void LookAtCamera()
    {
        // Если Canvas в World Space, заставляем его смотреть на камеру
        transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                         Camera.main.transform.rotation * Vector3.up);
    }

    private void UpdateSegments()
    {
        // Получаем текущее направление из параметров (индекс в массиве)
        int currentDirIndex = (int)weaponController.parameters.windUpDirection;

        for (int i = 0; i < directionImages.Length; i++)
        {
            if (directionImages[i] == null) continue;

            // Если индекс совпадает с активным направлением — красим в красный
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