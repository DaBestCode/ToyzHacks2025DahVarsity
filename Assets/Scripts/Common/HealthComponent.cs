// Assets/Scripts/Common/HealthComponent.cs
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class HealthEvent : UnityEvent<int> { }

public class HealthComponent : MonoBehaviour
{
    public int MaxHealth = 100;
    public int CurrentHealth { get; private set; }

    public HealthEvent OnHealthChanged;
    public UnityEvent OnDied;

    private void Awake()
    {
        CurrentHealth = MaxHealth;
    }

    public void SetMaxHealth(int max)
    {
        MaxHealth = max;
        CurrentHealth = max;
        OnHealthChanged?.Invoke(CurrentHealth);
    }

    public void SetHealth(int h)
    {
        CurrentHealth = Mathf.Clamp(h, 0, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth);
        if (CurrentHealth == 0) OnDied?.Invoke();
    }

    public void ApplyDamage(int damage)
    {
        SetHealth(CurrentHealth - damage);
    }

    public void Heal(int amount)
    {
        SetHealth(CurrentHealth + amount);
    }
}
