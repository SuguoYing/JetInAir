using UnityEngine;
using System.Collections.Generic;

namespace JetInAir
{
    public static class GameObjectExtensions
    {
        /// <summary>
        /// Gets all direct children of the GameObject (non-recursive).
        /// </summary>
        /// <param name="gameObject">The GameObject to get children from</param>
        /// <returns>A list of direct child GameObjects</returns>
        public static List<Transform> GetDirectChildren(this GameObject gameObject)
        {
            List<Transform> children = new List<Transform>();
            Transform transform = gameObject.transform;
            
            for (int i = 0; i < transform.childCount; i++)
            {
                children.Add(transform.GetChild(i));
            }
            
            return children;
        }
    }
}

