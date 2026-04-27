using System;
using System.Collections.Concurrent;
using UnityEngine;

/// <summary>
/// 用于将子线程中的操作调度到Unity主线程执行的单例工具。
/// </summary>
public class MainThreadDispatcher : MonoBehaviour
{
    private static MainThreadDispatcher _instance;
    private ConcurrentQueue<Action> _executionQueue = new ConcurrentQueue<Action>();

    /// <summary>
    /// 在主线程中执行指定的操作。
    /// </summary>
    public static void Execute(Action action)
    {
        if (_instance == null)
        {
            Debug.LogError("MainThreadDispatcher is not initialized! Please add it to your scene.");
            return;
        }
        _instance._executionQueue.Enqueue(action);
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    void Update()
    {
        while (_executionQueue.TryDequeue(out Action action))
        {
            action?.Invoke();
        }
    }
}