using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JetInAir
{
/// <summary>
/// 泛型对象池
/// </summary>
/// <typeparam name="T">必须实现IPoolObject接口</typeparam>
public class ObjectPool<T> : ObjectPoolBase where T : IPoolObject
{
    public ObjectPool(PoolParameter parameter)
    {
        if (parameter.prefab == null)
            throw new ArgumentNullException("Prefab cannot be null");
        
        PoolName = parameter.poolName;
        prefab = parameter.prefab;
        maxSize = parameter.maxSize;
        allowExpand = parameter.allowExpand;
        resetTransformOnRelease = parameter.resetTransformOnRelease;
        setActiveOnGet = parameter.setActiveOnGet;
        setActiveOnRelease = parameter.setActiveOnRelease;
        
        stack = new Stack<GameObject>();

        container = new GameObject($"{PoolName}_ObjectPool");
        
        // 预创建对象
        for (int i = 0; i < parameter.initialSize; i++)
        {
            CreateNewObject();
        }
    }
    
    /// <summary>
    /// 从池中获取对象
    /// </summary>
    public override GameObject Get()
    {
        GameObject obj;
        
        if (stack.Count == 0)
        {
            if (allowExpand)
            {
                if (maxSize > 0 && CountAll >= maxSize)
                {
                    Debug.LogWarning($"ObjectPool {PoolName} reached max size {maxSize}");
                    return null;
                }
                obj = CreateNewObject();
            }
            else
            {
                Debug.LogWarning($"ObjectPool {PoolName} is empty and cannot expand");
                return null;
            }
        }
        else
        {
            obj = stack.Pop();
        }
        
        if (obj.transform.parent != container.transform)
            obj.transform.SetParent(container.transform, true);

        // 配置获取的对象
        if (setActiveOnGet)
            obj.SetActive(true);
            
        var poolObject = obj.GetComponent<T>();
        poolObject?.OnGet();
        
        return obj;
    }
    
    /// <summary>
    /// 获取对象并返回组件
    /// </summary>
    public T GetComponent()
    {
        var obj = Get();
        return obj != null ? obj.GetComponent<T>() : default(T);
    }
    
    /// <summary>
    /// 释放对象回池
    /// </summary>
    public override void Release(GameObject obj)
    {
        if (obj == null) return;
        
        // 如果池已满，直接销毁对象
        if (maxSize > 0 && CountInactive >= maxSize)
        {
            Object.Destroy(obj);
            CountAll--;
            return;
        }
        
        var poolObject = obj.GetComponent<T>();
        poolObject?.OnRelease();
        
        if (setActiveOnRelease)
            obj.SetActive(false);
            
        obj.transform.SetParent(container.transform, true);
        if (resetTransformOnRelease)
        {
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;
        }
        
        stack.Push(obj);
    }
    
    /// <summary>
    /// 清空对象池
    /// </summary>
    public override void Clear()
    {
        while (stack.Count > 0)
        {
            var obj = stack.Pop();
            if (obj != null)
                Object.Destroy(obj);
        }
        CountAll = 0;

        if (container != null)
        {
            Object.Destroy(container);
            container = null;
        }
    }
    
    /// <summary>
    /// 创建新对象
    /// </summary>
    private GameObject CreateNewObject()
    {
        var obj = Object.Instantiate(prefab);
        var poolObject = obj.GetComponent<T>();
        
        if (poolObject != null)
        {
            poolObject.ObjectPoolBase = this;
        }
        else
        {
            Debug.LogWarning($"Prefab {prefab.name} doesn't implement IPoolObject interface");
        }
        
        obj.transform.SetParent(container.transform, true);
        
        if (setActiveOnRelease)
            obj.SetActive(false);
            
        stack.Push(obj);
        CountAll++;
        
        return obj;
    }
}
}