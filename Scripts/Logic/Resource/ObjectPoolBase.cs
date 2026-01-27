using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectPoolBase
{
    private Queue<GameObject> _queue = null;

    protected abstract GameObject CreateInstance();

    protected abstract void OnBeforeRent(GameObject InInstance);
    protected abstract void OnBeforeReturn(GameObject InInstance);

    protected virtual void OnClear(GameObject InInstance)
    {
        if (InInstance == null)
            return;

        var go = InInstance;
        if (go == null)
            return;

        UnityEngine.Object.Destroy(go);
    }

    public int GetCount => _queue.IsNullOrEmpty() ? 0 : _queue.Count;

    public GameObject Rent()
    {
        if (_queue.IsNullOrEmpty())
            _queue = new Queue<GameObject>();

        var instance = (_queue.Count > 0) ? _queue.Dequeue() : CreateInstance();

        OnBeforeRent(instance);
        return instance;
    }

    public void Return(GameObject InInstance)
    {
        if (InInstance == null)
            return;

        OnBeforeReturn(InInstance);

        if (_queue.Contains(InInstance) == true)
            return;

        _queue.Enqueue(InInstance);
    }

    public void Clear(bool InCallOnBeforeRent = false)
    {
        if (_queue.IsNullOrEmpty())
            return;

        while (_queue.Count != 0)
        {
            var instance = _queue.Dequeue();
            if (InCallOnBeforeRent)
            {
                OnBeforeRent(instance);
            }

            OnClear(instance);
        }
    }

    public void Preload(int InPreloadCount)
    {
        if (_queue.IsNullOrEmpty())
            _queue = new Queue<GameObject>();

        PreloadCore(InPreloadCount);
    }

    private void PreloadCore(int InPreloadCount)
    {
        for (int i = 0; i < InPreloadCount; i++)
        {
            try
            {
                var instance = CreateInstance();
                Return(instance);
            }
            catch (Exception ex)
            {
                break;
            }
        }
    }
}