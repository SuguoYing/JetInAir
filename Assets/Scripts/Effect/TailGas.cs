using System;
using UnityEngine;
using UnityEngine.Pool;

namespace JetInAir.EffectSystem
{
    public class TailGas:MonoBehaviour,IPoolObject
    {
        //TODO:优化尾气气泡，包括缩放，变种之类的
        public Animator anim;

        private float _timer;
        public float existTime = 1f;
        public void SetAnim(float index)
        {
            
        }
        public ObjectPoolBase ObjectPoolBase { get; set; }
        public void OnGet()
        {
            _timer = existTime;
        }

        public void OnRelease()
        {
            _timer = 0;
        }

        public void Update()
        {
            if (_timer <= 0)
            {
                ObjectPoolBase.Release(this.gameObject);
            }
            _timer -= Time.deltaTime;
        }
    }
}