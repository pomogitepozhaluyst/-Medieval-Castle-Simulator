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



    public ParticleSystem hitEffect;


    public Vector3 Position;
    public Vector3 Rotation;


    public virtual void HandleInput()
    {
        
    }
}

public enum WeaponType
{
    Unarmed = 0,    
    ShortSword = 1, 
    LongSword = 2,  
    Mace = 3,       
    Axe = 4,        
    Bow = 5,        
    Crossbow = 6,   
    HandGun = 7     
}