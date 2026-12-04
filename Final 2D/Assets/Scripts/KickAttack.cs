using System;
using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;
    private float _uptime;
    
    private void OnEnable()
    {
        _uptime = _lifetime;
    }
    
    private void Update()
    {
        _uptime -= Time.deltaTime;
        if (_uptime <= 0.0f)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.TryGetComponent<Kickable>(out Kickable kickable))
        {
            kickable.Kick(_kickAmount);
        }
    }
}