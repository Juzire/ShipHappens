using UnityEngine;

public class Hazard : MonoBehaviour
{
    public enum HazardType { Asteroid, Meteor, Laser }

    [Header("Hazard Classification")]
    [SerializeField] private HazardType hazardType = HazardType.Asteroid;

    [Header("Damage Settings")]
    [SerializeField] private int customDamage = 1;

    private int GetDamageAmount()
    {
        switch (hazardType)
        {
            case HazardType.Asteroid: return 2;  
            case HazardType.Meteor: return 4;
            case HazardType.Laser: return 6; 
            default: return customDamage;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckCollision(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckCollision(collision.gameObject);
    }

    private void CheckCollision(GameObject hitObject)
    {
        if (hitObject.CompareTag("Player"))
        {
            PlayerController player = hitObject.GetComponent<PlayerController>();
            if (player != null)
            {
                int finalDamage = GetDamageAmount();
                player.HandleHazardHit(gameObject, finalDamage);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}