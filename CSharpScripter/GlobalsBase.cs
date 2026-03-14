using System;
using System.Collections;
using JetBrains.Annotations;

namespace CSharpScripter;
[PublicAPI]
public abstract class GlobalsBase
{
    private static CoroutineHelper coroutineHelper => Plugin.CoroutineHelper;

    public void StartCoroutine(IEnumerator coroutine, string? id = null) => coroutineHelper.StartCoroutine(id, coroutine);
    public void StopCoroutine(string id) => coroutineHelper.RemoveCoroutine(id);
    public void AddUpdateCoroutine(string id, Action coroutine) => coroutineHelper.AddUpdateCoroutine(id, coroutine);
    public void RemoveUpdateCoroutine(string id, bool throwIfNotFound = true) =>
        coroutineHelper.RemoveUpdateCoroutine(id, throwIfNotFound);
    public void AddFixedUpdateCoroutine(string id, Action coroutine) =>
        coroutineHelper.AddFixedUpdateCoroutine(id, coroutine);
    public void RemoveFixedUpdateCoroutine(string id, bool throwIfNotFound = true) =>
        coroutineHelper.RemoveFixedUpdateCoroutine(id, throwIfNotFound);
}