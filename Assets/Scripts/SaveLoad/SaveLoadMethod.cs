using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace JetInAir
{
    /// <summary>
    /// 保存方法类型枚举
    /// </summary>
    public enum SaveMethod
    {
        Binary,         // 二进制保存
        Json,           // JSON保存
        PlayerPrefs,    // PlayerPrefs保存
        Xml             // XML保存
    } 
    /// <summary>
    /// JSON保存方法
    /// </summary>
    public class JsonSaveLoadMethod : ISaveLoadMethod
    {
        private string saveDirectory;
        
        public JsonSaveLoadMethod()
        {
            saveDirectory = Path.Combine(Application.persistentDataPath, "Saves");
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }
        }
        
        public bool Save<T>(string key, T data) where T : SaveLoadData
        {
            try
            {
                string filePath = Path.Combine(saveDirectory, $"{key}.json");
                string jsonData = JsonUtility.ToJson(data, true);
                File.WriteAllText(filePath, jsonData);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"JsonSaveLoadMethod Save Error: {e.Message}");
                return false;
            }
        }
        
        public T Load<T>(string key) where T : SaveLoadData
        {
            try
            {
                string filePath = Path.Combine(saveDirectory, $"{key}.json");
                if (!File.Exists(filePath))
                {
                    return null;
                }
                
                string jsonData = File.ReadAllText(filePath);
                return JsonUtility.FromJson<T>(jsonData);
            }
            catch (Exception e)
            {
                Debug.LogError($"JsonSaveLoadMethod Load Error: {e.Message}");
                return null;
            }
        }
        
        public bool Delete(string key)
        {
            try
            {
                string filePath = Path.Combine(saveDirectory, $"{key}.json");
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                Debug.LogError($"JsonSaveLoadMethod Delete Error: {e.Message}");
                return false;
            }
        }
        
        public bool Exists(string key)
        {
            string filePath = Path.Combine(saveDirectory, $"{key}.json");
            return File.Exists(filePath);
        }
        
        public List<string> GetAllSaveKeys()
        {
            List<string> keys = new List<string>();
            try
            {
                var files = Directory.GetFiles(saveDirectory, "*.json");
                foreach (var file in files)
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);
                    keys.Add(fileName);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"JsonSaveLoadMethod GetAllSaveKeys Error: {e.Message}");
            }
            return keys;
        }
        
        public void ClearAllSaves()
        {
            try
            {
                var files = Directory.GetFiles(saveDirectory, "*.json");
                foreach (var file in files)
                {
                    File.Delete(file);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"JsonSaveLoadMethod ClearAllSaves Error: {e.Message}");
            }
        }
    }
    /// <summary>
    /// 二进制保存方法
    /// </summary>
    public class BinarySaveLoadMethod : ISaveLoadMethod
    {
        private string saveDirectory;
        
        public BinarySaveLoadMethod()
        {
            saveDirectory = Path.Combine(Application.persistentDataPath, "BinarySaves");
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }
        }
        
        public bool Save<T>(string key, T data) where T : SaveLoadData
        {
            try
            {
                string filePath = Path.Combine(saveDirectory, $"{key}.dat");
                string jsonData = JsonUtility.ToJson(data);
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(jsonData);
                
                // 简单的XOR加密
                for (int i = 0; i < bytes.Length; i++)
                {
                    bytes[i] = (byte)(bytes[i] ^ 0xAA);
                }
                
                File.WriteAllBytes(filePath, bytes);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"BinarySaveLoadMethod Save Error: {e.Message}");
                return false;
            }
        }
        
        public T Load<T>(string key) where T : SaveLoadData
        {
            try
            {
                string filePath = Path.Combine(saveDirectory, $"{key}.dat");
                if (!File.Exists(filePath))
                {
                    return null;
                }
                
                byte[] bytes = File.ReadAllBytes(filePath);
                
                // 解密
                for (int i = 0; i < bytes.Length; i++)
                {
                    bytes[i] = (byte)(bytes[i] ^ 0xAA);
                }
                
                string jsonData = System.Text.Encoding.UTF8.GetString(bytes);
                return JsonUtility.FromJson<T>(jsonData);
            }
            catch (Exception e)
            {
                Debug.LogError($"BinarySaveLoadMethod Load Error: {e.Message}");
                return null;
            }
        }
        
        public bool Delete(string key)
        {
            try
            {
                string filePath = Path.Combine(saveDirectory, $"{key}.dat");
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                Debug.LogError($"BinarySaveLoadMethod Delete Error: {e.Message}");
                return false;
            }
        }
        
        public bool Exists(string key)
        {
            string filePath = Path.Combine(saveDirectory, $"{key}.dat");
            return File.Exists(filePath);
        }
        
        public List<string> GetAllSaveKeys()
        {
            List<string> keys = new List<string>();
            try
            {
                var files = Directory.GetFiles(saveDirectory, "*.dat");
                foreach (var file in files)
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);
                    keys.Add(fileName);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"BinarySaveLoadMethod GetAllSaveKeys Error: {e.Message}");
            }
            return keys;
        }
        
        public void ClearAllSaves()
        {
            try
            {
                var files = Directory.GetFiles(saveDirectory, "*.dat");
                foreach (var file in files)
                {
                    File.Delete(file);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"BinarySaveLoadMethod ClearAllSaves Error: {e.Message}");
            }
        }
    }


}