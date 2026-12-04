using System;
using UnityEngine;
using UnityEngine.Serialization;

public class KickAttack : MonoBehaviour
{
    [FormerlySerializedAs("_lifetime")] [SerializeField] private float _hitboxLifetime = 0.1f;
    [SerializeField] private float power = 1f;
    [SerializeField] private bool isLeftKick;
    private float _uptime;
    
    private void OnEnable()
    {
        _uptime = _hitboxLifetime;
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
            Vector3 force = new Vector3((isLeftKick ? -1 : 1) * power, power, 0);
            kickable.Kick(force);
        }
    }
}