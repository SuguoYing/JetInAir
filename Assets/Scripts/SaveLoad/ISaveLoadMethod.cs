using System.Collections.Generic;

namespace JetInAir
{
    public interface ISaveLoadMethod
    {
        bool Save<T>(string key, T data) where T : SaveLoadData;
        T Load<T>(string key) where T : SaveLoadData;
        bool Delete(string key);
        bool Exists(string key);
        List<string> GetAllSaveKeys();
        void ClearAllSaves();
    }
}