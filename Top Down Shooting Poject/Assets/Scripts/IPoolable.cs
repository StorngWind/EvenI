using UnityEngine;
using System;
public interface IPoolable
{
    void OnSpawn();
    void Initialize(Action<GameObject> returnToPool);
}
