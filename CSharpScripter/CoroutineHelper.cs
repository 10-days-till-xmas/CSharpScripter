using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace CSharpScripter;

public sealed class CoroutineHelper : MonoBehaviour
{
    private readonly Dictionary<string, Action> _updateCoroutines = new();
    private readonly Dictionary<string, Action> _fixedUpdateCoroutines = new();
    private readonly Dictionary<string, Coroutine> _coroutines = new();
    private void Update() => _updateCoroutines.Do(static kvp => kvp.Value());
    private void FixedUpdate() => _fixedUpdateCoroutines.Do(static kvp => kvp.Value());

    public void AddUpdateCoroutine(string id, Action coroutine)
    {
        if (!_updateCoroutines.TryAdd(id, coroutine))
            throw new InvalidOperationException($"Coroutine with id {id} already exists.");
    }
    public void RemoveUpdateCoroutine(string id, bool throwIfNotFound = true)
    {
        if (!_updateCoroutines.Remove(id) && throwIfNotFound)
            throw new KeyNotFoundException($"No coroutine found with id {id}.");
    }

    public void AddFixedUpdateCoroutine(string id, Action coroutine)
    {
        if (!_fixedUpdateCoroutines.TryAdd(id, coroutine))
            throw new InvalidOperationException($"Coroutine with id {id} already exists.");
    }
    public void RemoveFixedUpdateCoroutine(string id, bool throwIfNotFound = true)
    {
        if (!_fixedUpdateCoroutines.Remove(id) && throwIfNotFound)
            throw new KeyNotFoundException($"No coroutine found with id {id}.");
    }

    public void StartCoroutine(string? id, IEnumerator coroutine)
    {
        if (id != null)
        {
            if (_coroutines.ContainsKey(id))
                throw new InvalidOperationException($"Coroutine with id {id} already exists.");
            _coroutines.Add(id, StartCoroutine(coroutine));
        }
        else StartCoroutine(coroutine);
    }
    public void RemoveCoroutine(string id)
    {
        if (!_coroutines.TryGetValue(id, out var coroutine))
            throw new KeyNotFoundException($"No coroutine found with id {id}.");
        StopCoroutine(coroutine);
        _coroutines.Remove(id);
    }
}