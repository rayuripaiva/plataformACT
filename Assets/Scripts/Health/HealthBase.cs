using UnityEngine;
using System;
public class HealthBase : MonoBehaviour
{
    public Action OnKill;
    public int startLife = 20;

    public bool destroyOnkill = false;

    private int _currentLife;
    private bool _isDead;

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        _isDead = false;
        _currentLife = startLife;
    }


    public void Damage(int damage)
    {
        if (_isDead) return;

        _currentLife -= damage;

        if (_currentLife <= 0)
        {
            Kill();
        }

    }

    private void Kill()
    {
        _isDead = true;

        if (destroyOnkill)
        {
            Destroy(gameObject);
        }
        OnKill?.Invoke();
    }
}
