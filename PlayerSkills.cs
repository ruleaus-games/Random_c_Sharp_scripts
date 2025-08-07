using UnityEngine;
using System;

public class PlayerSkills : MonoBehaviour
{
    public int _Health;
    [SerializeField] int _Level;
    [SerializeField] float _xp;
    [SerializeField] float xp_needed;
    [SerializeField] int _LevelMax = 100;
    [SerializeField] int _Points;
    [SerializeField] int _HealthMax = 100;

    private void Awake()
    {
        _Health = 100;
        _Level = 1;
        _xp = 0;
    }
    private void Update()
    {
        XpLogic();
        MiscLogic();
    }

    private void XpLogic()
    {
        // Simple Level Up Logic
        xp_needed = Mathf.Round(50 + (_Level * _Level * 10));
        if (_xp >= xp_needed)
        {
            if (_Level <= _LevelMax)
            {
                _Level += 1;
                _xp -= xp_needed;
                _Points += 1;
                Debug.Log($"Leveled Up! Now Level {_Level}. Points: {_Points}");
            }
        }
    }

    private void MiscLogic()
    {
        if (_Health > _HealthMax)
        {
            _Health = _HealthMax;
        }
        if (_Level > _LevelMax)
        {
            _Level = _LevelMax;
        }
    }
}
