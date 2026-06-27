using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Basic Settings")]
    public WeaponType weaponType;
    public string weaponName;

    [Header("Combat Stats")]
    public float baseDamage = 10f;
    public float staminaCost = 15f;

    public Parameters humanParameters;

    [Header("Visual & Audio")]
//    public AudioClip attackSound;
//    public AudioClip hitSound;
//    public ParticleSystem trailEffect;
    public ParticleSystem hitEffect;


    public Vector3 Position;
    public Vector3 Rotation;


    public virtual void HandleInput()
    {
        
    }
}

public enum WeaponType
{
    Unarmed = 0,    // Кулаки
    ShortSword = 1, // Короткий меч
    LongSword = 2,  // Длинный меч
    Mace = 3,       // Булава
    Axe = 4,        // Топор
    Bow = 5,        // Лук
    Crossbow = 6,   // Арбалет
    HandGun = 7     // Ручница
}