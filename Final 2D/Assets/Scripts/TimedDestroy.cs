using UnityEngine;
using UnityEngine.Serialization;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    [FormerlySerializedAs("lifespan")] [SerializeField] private float _lifespan;
    private float _timeRemaining;

    private void Start()
    {
        _timeRemaining = _lifespan;
    }
    private void Update()
    {
        _timeRemaining -= Time.deltaTime;
        if (_timeRemaining <= 0)
        {
            Destroy(gameObject);
        }
    }
}
